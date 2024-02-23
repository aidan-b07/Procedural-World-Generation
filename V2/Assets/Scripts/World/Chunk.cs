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

public class Chunk : MonoBehaviour {
    public ChunkData data;
    public MeshFilter meshFilter;
    public MeshCollider meshCollider;
    public MeshRenderer meshRenderer;

    private Material biomeMaterial = null;
    private string prodominantBiome;

    private List<NoiseMap> structureNoise;

    public void InitialiseScript(Vector3 offset, int lod, WorldRenderer renderer) {
        data = new ChunkData(offset, lod);

        run_async();
    }

    #region Chunk Loading
    public async void run_async() {
            await calculateVertices();

        await Task.Run(async () => {
            await calculateTriangles();
        });

        await Task.Run(async () => {
            await calculateUv();
        });

        await Task.Run(async () => {
            await calculateNormals();
        });

        await applyMesh();

        data.isLoaded = true;

        await Task.Run(async () => {
            await loadStructureNoise();
        });

        await calculateStructurePositionsV2();

        await loadStructures();
        
        TimeLogger.Instance.grass_chunk_batch.printMessage();
        TimeLogger.Instance.grass_chunk_hits.printMessage();
        TimeLogger.Instance.grass_chunk_points.printMessage();
        TimeLogger.Instance.grass_chunk_valid.printMessage();
        
    }
    public async void calculate_grass_async() {
        await calculateGrassChunks();
    }

    #endregion

    #region Chunk Calculations
    private async Task calculateVertices() {
        #region TimeLog
        TimeLogger.Instance.vertexTimer.startTimer();
        #endregion

        Vector3[] vertices = new Vector3[WorldProperties.Instance.chunk_vertex_count];
        data.local_noise = new float[WorldProperties.Instance.chunk_vertex_length, WorldProperties.Instance.chunk_vertex_length];
        data.biomes = new Biome[WorldProperties.Instance.chunk_vertex_length, WorldProperties.Instance.chunk_vertex_length];

        int count = 0;

        for (int i = 0; i < WorldProperties.Instance.chunk_vertex_length; i++) {
            for (int j = 0; j < WorldProperties.Instance.chunk_vertex_length; j++) {
                // The local x + z positions of the vertex
                float x = i * WorldProperties.Instance.chunk_step_size;
                float z = j * WorldProperties.Instance.chunk_step_size;

                // The global x + z positions of the vertex
                float x_global = x + data.offset.x;
                float z_global = z + data.offset.z;

                // Local y position
                float y = TerrainHandler.Instance.getNoiseAtPosition(x_global, z_global);

                // Get biome at position + apply noise
                Biome biome = WorldProperties.Instance.biome_manager.getBiomeAtPoint(x_global, z_global);
                //float biome_noise = biome.calculateNoiseAtPoint(x_global, z_global);
                //y += biome_noise;

                // Save useful data
                //data.local_noise[i, j] = biome_noise;
                data.biomes[i, j] = biome;


                // Local position of vertex
                Vector3 position = new Vector3(x, y, z);

                // Apply vertex
                vertices[count] = position;

                count++;
            }
        }

        data.vertices = vertices;

        #region TimeLog
        TimeLogger.Instance.vertexTimer.stopTimer();
        #endregion
    }
    private async Task calculateTriangles() {
        #region TimeLog
        TimeLogger.Instance.triangleTimer.startTimer();
        #endregion

        int[] triangles = new int[WorldProperties.Instance.chunk_triangle_count];

        int count = 0;

        for (int i = 0; i < WorldProperties.Instance.chunk_vertex_length - 1; i++) {
            for (int j = 0; j < WorldProperties.Instance.chunk_vertex_length - 1; j++) {
                int baseIndex = j + i * WorldProperties.Instance.chunk_vertex_length;

                /*  
                 *  1/3--------4
                 *   | \__     |
                 *   |    \__  |
                 *   |       \ |
                 *   0--------2/5
                 *  
                 */

                triangles[count] = baseIndex;
                triangles[count + 1] = triangles[count + 3] = baseIndex + 1;
                triangles[count + 2] = triangles[count + 5] = baseIndex + WorldProperties.Instance.chunk_vertex_length;

                // triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = baseIndex + 1 + WorldProperties.Instance.chunk_vertex_length;
                // triangles[count + 5] = baseIndex + WorldGenerator.Instance.chunk_vertex_length;

                count += 6;
            }
        }

        data.triangles = triangles;

        #region TimeLog
        TimeLogger.Instance.triangleTimer.stopTimer();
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
        meshFilter.mesh.vertices = data.vertices;
        meshFilter.mesh.triangles = data.triangles;
        meshFilter.mesh.uv = data.uv;
        meshFilter.mesh.normals = data.normals;

        meshCollider.convex = false;
        meshCollider.sharedMesh = meshFilter.sharedMesh;
        meshCollider.sharedMesh.RecalculateNormals();
        //meshCollider.sharedMesh.RecalculateBounds();

    }
    #endregion

    #region Get Biome Count
    private void CountBiomesInRow(int row, Dictionary<string, int> count) {
        for (int i = 0; i < WorldProperties.Instance.chunk_vertex_length; i++) {
            IncrementBiomeCount(data.biomes[i, row], count);
        }
    }
    private void CountBiomesInColumn(int column, Dictionary<string, int> count) {
        for (int j = 1; j < WorldProperties.Instance.chunk_vertex_length - 1; j++) {
            IncrementBiomeCount(data.biomes[column, j], count);
        }
    }
    private void IncrementBiomeCount(Biome biome, Dictionary<string, int> count) {
        string biomeName = biome.getName();
        count.TryGetValue(biomeName, out int currentCount);
        count[biomeName] = currentCount + 1;
    }
    #endregion

    #region RealTime
    public async void realtime_reload() {

        await calculateVertices();

            meshFilter.mesh.vertices = data.vertices;
            meshCollider.sharedMesh = meshFilter.sharedMesh;
            meshCollider.sharedMesh.RecalculateNormals();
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
    private async Task loadStructureNoise() {
        structureNoise = new List<NoiseMap>();

        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, 0.0005f);
        one.setAbsolute(true);

        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, 0.001f);
        two.setAbsolute(true);

        structureNoise.Add(one);
        structureNoise.Add(two);
    }
    private async Task loadStructuresV1() {
        List<Vector2> points = new PoissonDiskSampling(WorldProperties.Instance.CHUNK_POS_OFFSET_CONST, WorldProperties.Instance.biome_manager.getBiomeFromName(prodominantBiome).getStructureRadius()).Sample(data.offset.x, data.offset.y);


        List<SamplePoint> samples = new List<SamplePoint>();

        foreach (Vector2 p in points) {
            Vector3 world_pos = data.offset + new Vector3(p.x, 1000, p.y);

            // Filter out if too close to biome boundary
            float blend_strength = WorldProperties.Instance.biome_manager.getBlendStrengthAtPoint(world_pos.x, world_pos.z);
            if (blend_strength < 0.75f) continue;
            //if (getStructureNoiseAtPoint(world_pos) < 0.5f) continue;

            RaycastHit hit;
            if (Physics.Raycast(world_pos, Vector3.down, out hit)) {
                samples.Add(new SamplePoint(hit.point, p, data.biomes, this));
            }
        }

        foreach (SamplePoint sample in samples) {
            sample.placeObject(this);
        }
    }
    private async Task calculateStructurePositionsV2() {
        List<Vector2> points = new PoissonDiskSampling(
            WorldProperties.Instance.CHUNK_POS_OFFSET_CONST,
            500f
        ).Sample(data.offset.x, data.offset.y);

        List<SamplePoint> samples = new List<SamplePoint>();

        // Define a list to store raycast commands
        var commands = new NativeArray<RaycastCommand>(points.Count, Allocator.TempJob);
        var results = new NativeArray<RaycastHit>(points.Count, Allocator.TempJob);

        await Task.Run(async () => {
            // Fill the raycast command array
            for (int i = 0; i < points.Count; i++) {
                Vector3 worldPos = data.offset + new Vector3(points[i].x, 1000, points[i].y);
                float blendStrength = WorldProperties.Instance.biome_manager.getBlendStrengthAtPoint(worldPos.x, worldPos.z);

                // Filter out points too close to biome boundary
                if (blendStrength >= 0.75f) {
                    commands[i] = new RaycastCommand(worldPos, Vector3.down, QueryParameters.Default);
                }
            }
        });

        // Schedule the raycast job
        JobHandle handle = RaycastCommand.ScheduleBatch(commands, results, 1, default(JobHandle));
        handle.Complete();

        // Process the results and create sample points
        for (int i = 0; i < results.Length; i++) {
            if (results[i].collider != null) {
                Vector2 point = points[i];
                samples.Add(new SamplePoint(results[i].point, point, data.biomes, this));
            }
        }

        // Dispose of native arrays
        commands.Dispose();
        results.Dispose();

        data.structures = samples;
    }
    private async Task calculateStructurePositions() {
        List<Vector2> points = new PoissonDiskSampling(
            WorldProperties.Instance.CHUNK_POS_OFFSET_CONST,
            WorldProperties.Instance.biome_manager.getBiomeFromName(prodominantBiome).getStructureRadius()
        ).Sample(data.offset.x, data.offset.y);

        List<SamplePoint> validPoints = new List<SamplePoint>();

        float lengthRecip = 1f / (float)WorldProperties.Instance.CHUNK_POS_OFFSET_CONST;

        foreach (Vector2 p in points) {
            Vector3 worldPos = data.offset + new Vector3(p.x, 0, p.y);

            // Filter out if too close to biome boundary
            float blendStrength = WorldProperties.Instance.biome_manager.getBlendStrengthAtPoint(worldPos.x, worldPos.z);
            if (blendStrength < 0.75f) continue;

            int vertexX = Mathf.RoundToInt(p.x * lengthRecip);
            int vertexZ = Mathf.RoundToInt(p.y * lengthRecip);

            // Calculate the index of the vertex in the vertices array
            int vertexIndex = vertexZ * WorldProperties.Instance.chunk_vertex_length + vertexX;

            // Retrieve the y-coordinate from the corresponding vertex in the vertices array
            float yPos = data.vertices[vertexIndex].y;

            // Update the y-coordinate of the world position
            worldPos.y = yPos;

            validPoints.Add(new SamplePoint(worldPos, p, data.biomes, this));
        }

        data.structures = validPoints;
    }
    private async Task loadStructures() {
        foreach (SamplePoint sample in data.structures) {

            sample.placeObject(this);
        }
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