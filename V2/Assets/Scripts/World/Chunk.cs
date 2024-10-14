using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Threading;
using System;
using Unity.Jobs;
using System.Linq;
using Unity.Collections;
using System.Threading.Tasks;
using UnityEngine.UIElements;
using System.Drawing;
using Color = UnityEngine.Color;
using Unity.Mathematics;

public class Chunk : MonoBehaviour {
    public ChunkData data;
    public MeshFilter meshFilter;
    public MeshCollider meshCollider;
    public MeshRenderer meshRenderer;

    private Material biomeMaterial = null;
    private string prodominantBiome;


    private List<GameObject> structures = new List<GameObject>();

    public void InitialiseScript(Vector3 offset, int lod, WorldRenderer renderer) {
        data = new ChunkData(offset, lod);

        run_async();
    }

    #region Chunk Loading
    public async void run_async() {
        await calculateVerticesParallel();

        await Task.Yield();

        await Task.Run(async () => {
            await calculateUv();
        });

        await Task.Yield();

        await Task.Run(async () => {
            await calculateNormals();
        });

        await Task.Yield();

        await applyMesh();

        data.isLoaded = true;

        TimeLogger.Instance.vertexTimer.printMessage();
        TimeLogger.Instance.uvTimer.printMessage();
        TimeLogger.Instance.meshApplyTimer.printMessage();

        /*
        // Foliage
        await calculateStructurePositionsV2(500f, StructureSize.LARGE);
        await calculateStructurePositionsV2(200f, StructureSize.MEDIUM);
        await calculateStructurePositionsV2(50f, StructureSize.SMALL);
        await loadStructures();
        */
        /*
        TimeLogger.Instance.grass_chunk_batch.printMessage();
        TimeLogger.Instance.grass_chunk_hits.printMessage();
        TimeLogger.Instance.grass_chunk_points.printMessage();
        TimeLogger.Instance.grass_chunk_valid.printMessage();
        */
    }
    public async void calculate_grass_async() {
        await calculateGrassChunks();
    }

    #endregion

    #region Chunk Calculations
    private async Task calculateVerticesParallel() {
        #region TimeLog
        TimeLogger.Instance.vertexTimer.startTimer();
        #endregion

        Vector3[] vertices = TerrainHandler.Instance.GetChunkVertices(data.offset);
        data.vertices = vertices;

        #region TimeLog
        TimeLogger.Instance.vertexTimer.stopTimer();
        #endregion
    }

    // We can easily change this to parallel
    private async Task calculateUv() {
        #region TimeLog
        TimeLogger.Instance.uvTimer.startTimer();
        #endregion

        Vector2[] uv = new Vector2[data.vertices.Length];

        int count = 0;
        foreach (Vector3 v in data.vertices) {
            uv[count] = new Vector2((float)(v.x / WorldProperties.Instance.CHUNK_POS_OFFSET_CONST_ABS), (float)(v.z / WorldProperties.Instance.CHUNK_POS_OFFSET_CONST_ABS));
            count++;
        }

        data.uv = uv;

        #region TimeLog
        TimeLogger.Instance.uvTimer.stopTimer();
        #endregion
    }
    private async Task applyMesh() {
        #region TimeLog
        TimeLogger.Instance.meshApplyTimer.startTimer();
        #endregion

        meshFilter.mesh.vertices = data.vertices; 
        meshFilter.mesh.triangles = data.triangles;
        meshFilter.mesh.uv = data.uv;
        meshFilter.mesh.normals = data.normals;

        if (WorldProperties.Instance.load_colliders)
        {
            meshCollider.enabled = true;
            meshCollider.convex = false;
            meshCollider.sharedMesh = meshFilter.sharedMesh;
            meshCollider.sharedMesh.RecalculateNormals();
            meshCollider.sharedMesh.RecalculateBounds();
        }
        else
        {
            meshCollider.enabled = false;
        }

        #region TimeLog
        TimeLogger.Instance.meshApplyTimer.stopTimer();
        #endregion
    }
    #endregion


    #region RealTime
    public async void realtime_reload() {

        await calculateVerticesParallel();

        await Task.Yield();

        await calculateNormals();

        await Task.Yield();

        meshFilter.mesh.vertices = data.vertices;
        meshFilter.mesh.normals = data.normals;

        meshCollider.convex = false;
        meshCollider.sharedMesh = meshFilter.sharedMesh;
        meshCollider.sharedMesh.RecalculateNormals();
        meshCollider.sharedMesh.RecalculateBounds();
    }
    #endregion

    #region class utils
    private async Task calculateNormals() {
        TimeLogger.Instance.normalCalcTimer.startTimer();

        Vector3[] normals = new Vector3[data.vertices.Length];

        // Calculate face normals
        for (int i = 0; i < data.triangles.Length; i += 3) {
            int vertIndexA = data.triangles[i];
            int vertIndexB = data.triangles[i + 1];
            int vertIndexC = data.triangles[i + 2];

            Vector3 sideAB = data.vertices[vertIndexB] - data.vertices[vertIndexA];
            Vector3 sideAC = data.vertices[vertIndexC] - data.vertices[vertIndexA];

            Vector3 faceNormal = Vector3.Cross(sideAB, sideAC).normalized;

            normals[vertIndexA] += faceNormal;
            normals[vertIndexB] += faceNormal;
            normals[vertIndexC] += faceNormal;
        }

        // Normalize vertex normals
        for (int i = 0; i < normals.Length; i++) {
            normals[i] = normals[i].normalized;
        }

        data.normals = normals;

        TimeLogger.Instance.normalCalcTimer.stopTimer();
    }
    #endregion

    #region Structures
    private async Task calculateStructurePositionsV2(float radius, StructureSize size) {
        List<Vector2> points = new PoissonDiskSampling(
            WorldProperties.Instance.CHUNK_POS_OFFSET_CONST,
            radius
        ).Sample(data.offset.x, data.offset.y);

        List<SamplePoint> samples = new List<SamplePoint>();

        // Define a list to store raycast commands
        var commands = new NativeArray<RaycastCommand>(points.Count, Allocator.TempJob);
        var results = new NativeArray<RaycastHit>(points.Count, Allocator.TempJob);

        float x = 100f;
        float y = -1;

        await Task.Run(async () => {
            // Fill the raycast command array
            for (int i = 0; i < points.Count; i++) {
                Vector3 worldPos = data.offset + new Vector3(points[i].x, 10000, points[i].y);

                float foliage_density = TerrainHandler.Instance.GetFoliageDensityAtPoint(worldPos.x, worldPos.z);
                float chance = Mathf.Abs(worldPos.GetHashCode() % 100);

                if (foliage_density > y) y = foliage_density;
                if (foliage_density < x) x = foliage_density;

                if (chance < foliage_density) {
                    commands[i] = new RaycastCommand(worldPos, Vector3.down, QueryParameters.Default);
                }
            }
        });

        Debug.Log("Highest: " + y + "\nLowest" + x);

        // Schedule the raycast job
        JobHandle handle = RaycastCommand.ScheduleBatch(commands, results, 1, default(JobHandle));
        handle.Complete();

        // Process the results and create sample points
        for (int i = 0; i < results.Length; i++) {
            if (results[i].collider != null) {
                Vector2 point = points[i];
                samples.Add(new SamplePoint(results[i].point, point, data.biomes, this, size));
            }
        }

        // Dispose of native arrays
        commands.Dispose();
        results.Dispose();

        data.structures.AddRange(samples);
    }
    private async Task loadStructures() {
        foreach (SamplePoint sample in data.structures) {
            structures.Add(sample.placeObject(this));
        }
    }
    public async void RECALC_STRUCTURES() {
        foreach(GameObject o in structures) {
            Destroy(o);
        }

        structures.Clear();

        await calculateStructurePositionsV2(500f, StructureSize.LARGE);
        await loadStructures();
    }
    #endregion

    #region Grass    
    public async Task calculateGrassChunks() {
        TimeLogger.Instance.grassChunkTimer.startTimer();

        GrassChunk[,] gChunks = new GrassChunk[WorldProperties.Instance.chunk_grass_subdivisions_length, WorldProperties.Instance.chunk_grass_subdivisions_length];

        for (int i = 0; i < WorldProperties.Instance.chunk_grass_subdivisions_length; i++) {
            for (int j = 0; j < WorldProperties.Instance.chunk_grass_subdivisions_length; j++) {
                GrassChunk chunk = new GrassChunk(data.offset, i * WorldProperties.Instance.chunk_grass_subdivision_offset, j * WorldProperties.Instance.chunk_grass_subdivision_offset, this);
                //chunk.CalculateGrassPositions(data.offset, i * WorldGenerator.Instance.chunk_grass_subdivision_offset, j * WorldGenerator.Instance.chunk_grass_subdivision_offset);
                chunk.Calculate();
                gChunks[i, j] = chunk;
            }
        }

        data.grass_chunks = gChunks;

        Debug.Log("Grass chunks loaded");

        TimeLogger.Instance.grassChunkTimer.stopTimer();
    }
    public List<GrassChunk> getGrassChunksInRadius(Vector2 origin, float radius) {
        List<GrassChunk> a = new List<GrassChunk>();

        for (int i = 0; i < WorldProperties.Instance.chunk_grass_subdivisions_length; i++) {
            for (int j = 0; j < WorldProperties.Instance.chunk_grass_subdivisions_length; j++) {
                GrassChunk gChunk = data.grass_chunks[i, j];

                if (Vector2.SqrMagnitude(new Vector2(gChunk.world_position.x, gChunk.world_position.z) - origin) < radius * radius) {
                    a.Add(gChunk);
                }
            }
        }

        return a;
    }
    public void unloadGrassChunks() {
        data.grass_batches = null;
        data.grass_chunks = null;
    }

    #endregion

    #region Debug Gizmos
    void OnDrawGizmosSelected() {
        float offset = WorldProperties.Instance.chunk_grass_subdivision_offset * 0.5f;
        Vector3 size = new Vector3(offset, 0, offset);
        foreach (GrassChunk gc in data.grass_chunks) {
            if (gc.isLoaded) {
                Gizmos.color = new Color(1, 0, 0, 0.5f);

                Gizmos.DrawCube(gc.world_position + size, size);
            }
        }


    }
    private void OnDrawGizmos() {
        if(data.debug_highlight) {
            float offset = WorldProperties.Instance.CHUNK_POS_OFFSET_CONST * 0.5f;
            Vector3 size = new Vector3(offset, 100, offset);
            Gizmos.color = new Color(0, 1, 0, 0.5f);

            Gizmos.DrawCube(data.offset + size, size * 2f);
        }
    }
    #endregion
}

/*
 * For biome blending we could just take the adjacent 10 values for biomes and blend based on that...
 * So:
 *         X
 *         X
 *         X
 *         X
 * X X X X O X X X X
 *         X
 *         X
 *         X
 *         X
 */