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

public class Chunk {
    public GameObject chunk;

    public ChunkData data;
    public MeshFilter meshFilter;
    public MeshCollider meshCollider;
    public MeshRenderer meshRenderer;

    private Material biomeMaterial = null;
    private string prodominantBiome;
    private TextureContainer prodominantMaterial;

    private List<NoiseMap> structureNoise;

    // For generating the class without loading values
    public Chunk(Vector3 offset, int lod) {
        data = new ChunkData(offset, lod);

        run_async();
    }

    public Chunk(Vector3 offset, int lod, WorldRenderer renderer) {
        data = new ChunkData(offset, lod);

        run_async();

        //renderer.loaded_chunks[i, j] = this;
    }
    public Chunk(Vector3 offset, int lod, bool t) {
        data = new ChunkData(offset, lod);

        calculateVertices();
        calculateTriangles();
        calculateUv();
        calculateNormals();
        calculateTextureV3();
        applyMesh();

        loadStructureNoise();
        loadStructures();

        calculateGrassChunks();
    }


    #region Chunk Loading
    public async void run_async() {
        await Task.Run(() => calculateVertices());
        await Task.Run(() => calculateTriangles());
        await Task.Run(() => calculateUv());
        await Task.Run(() => calculateNormals());
        await Task.Run(() => calculateTextureV3());
        await Task.Run(() => applyMesh());
        await Task.Run(() => loadStructureNoise());
        await Task.Run(() => loadStructures());
        await Task.Run(() => calculateGrassChunks());

    }
    public IEnumerator RunMethodsPerFrame() {
        yield return RunMethodAndYield(calculateVertices);
        yield return RunMethodAndYield(calculateTriangles);
        yield return RunMethodAndYield(calculateUv);
        yield return RunMethodAndYield(calculateNormals);
        yield return RunMethodAndYield(calculateTextureV3);
        yield return RunMethodAndYield(applyMesh);
        yield return RunMethodAndYield(loadStructureNoise);
        yield return RunMethodAndYield(loadStructures);
        yield return RunMethodAndYield(calculateGrassChunks);
    }
    private IEnumerator RunMethodAndYield(Action method) {
        method?.Invoke(); // Invoke the method if it's not null

        // Wait for the end of the frame
        yield return null;
    }

    #endregion

    #region Chunk Calculations
    private void calculateVertices() {
        #region TimeLog
        TimeLogger.Instance.vertexTimer.startTimer();
        #endregion

        Vector3[] vertices = new Vector3[WorldGenerator.Instance.chunk_vertex_count];
        data.local_noise = new float[WorldGenerator.Instance.chunk_vertex_length, WorldGenerator.Instance.chunk_vertex_length];
        data.biomes = new Biome[WorldGenerator.Instance.chunk_vertex_length, WorldGenerator.Instance.chunk_vertex_length];

        int count = 0;

        for (int i = 0; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            for (int j = 0; j < WorldGenerator.Instance.chunk_vertex_length; j++) {
                // The local x + z positions of the vertex
                float x = i * WorldGenerator.Instance.chunk_step_size;
                float z = j * WorldGenerator.Instance.chunk_step_size;

                // The global x + z positions of the vertex
                float x_global = x + data.offset.x;
                float z_global = z + data.offset.z;

                // Local y position
                float y = applyGlobalNoise(x_global, z_global);

                // Get biome at position + apply noise
                Biome biome = WorldGenerator.Instance.biome_manager.getBiomeAtPoint(x_global, z_global);
                float biome_noise = biome.calculateNoiseAtPoint(x_global, z_global);
                y += biome_noise;

                // Save useful data
                data.local_noise[i, j] = biome_noise;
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


    private void calculateTriangles() {
        #region TimeLog
        TimeLogger.Instance.triangleTimer.startTimer();
        #endregion

        int[] triangles = new int[WorldGenerator.Instance.chunk_triangle_count];

        int count = 0;

        for (int i = 0; i < WorldGenerator.Instance.chunk_vertex_length - 1; i++) {
            for (int j = 0; j < WorldGenerator.Instance.chunk_vertex_length - 1; j++) {
                int baseIndex = j + i * WorldGenerator.Instance.chunk_vertex_length;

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
                triangles[count + 2] = triangles[count + 5] = baseIndex + WorldGenerator.Instance.chunk_vertex_length;

                // triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = baseIndex + 1 + WorldGenerator.Instance.chunk_vertex_length;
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
    private void calculateUv() {
        #region TimeLog
        TimeLogger.Instance.uvTimer.startTimer();
        #endregion

        Vector2[] uv = new Vector2[data.vertices.Length];

        int count = 0;
        foreach (Vector3 v in data.vertices) {
            uv[count] = new Vector2((float)(v.x / WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST_ABS), (float)(v.z / WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST_ABS));
            count++;
        }

        data.uv = uv;

        #region TimeLog
        TimeLogger.Instance.uvTimer.stopTimer();
        #endregion
    }
    private void calculateTextureV3() {
        #region TimeLog
        TimeLogger.Instance.textureTimer.startTimer();
        #endregion

        /*
        // If all vertex lengths have max blend, use same material
        if(checkEdgeStrength()) {
            this.biomeMaterial = data.biomes[0, 0].getTextureContainer().material;

            #region TimeLog
            TimeLogger.Instance.textureTimer.stopTimer();
            #endregion

            return;
        }
        */

        // If not, do this

        // Get prodominant biome
        GetBiomeCount();

        Dictionary<string, Color[]> texture_pixels = new Dictionary<string, Color[]>();//= prodominantMaterial.map_values;

        int count = 0;

        for (int i = 0; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            for (int j = 0; j < WorldGenerator.Instance.chunk_vertex_length; j++) {
                // texture.SetPixel(i, j, data.biomes[i, j].calculateTextureAtPoint(data.local_noise[i, j]));

                Biome biome = data.biomes[i, j];
                // if (biome.getName().Equals(prodominantBiome)) continue;
                Vector3 world_position = data.vertices[count] + data.offset;
                Vector3 normal = data.normals[count];

                int base_pixel_x = i * TextureReference.pixels_per_vertex;
                int base_pixel_y = j * TextureReference.pixels_per_vertex;

                count++;

                for (int k = 0; k < TextureReference.pixels_per_vertex; k++) {
                    for (int l = 0; l < TextureReference.pixels_per_vertex; l++) {
                        int pixel_x = base_pixel_x + k;
                        int pixel_y = base_pixel_y + l;


                        #region TimeLog
                        TimeLogger.Instance.textureTimer_calculation.startTimer();
                        #endregion

                        // Runlength encode biomes?

                        // Get a pixel for each map
                        Dictionary<string, Color32> texture_data = biome.calculateTextureAtPoint(world_position, pixel_x, pixel_y, normal);

                        // For each map
                        foreach (string texture_name in texture_data.Keys) {

                            // If the final material map doesn't already contain the texture type
                            if (!texture_pixels.ContainsKey(texture_name)) {
                                texture_pixels.Add(texture_name, new Color[WorldGenerator.Instance.chunk_texture_size_squared]);
                            }

                            texture_pixels[texture_name][pixel_x + pixel_y * WorldGenerator.Instance.chunk_texture_size] = texture_data[texture_name];

                        }
                        #region TimeLog
                        TimeLogger.Instance.textureTimer_calculation.stopTimer();
                        #endregion
                    }
                }
            }
        }

        data.texture_data = texture_pixels;

        #region TimeLog
        TimeLogger.Instance.textureTimer.stopTimer();
        #endregion
    }

    private bool checkEdgeStrength() {

        // Get initial biome to compare others to
        Biome initial_biome = data.biomes[0, 0];

        // Check bottom row
        for (int i = 1; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            Biome biome = data.biomes[i, 0];

            if (biome.GetType() != initial_biome.GetType()) {
                return false;
            }
        }

        // Check top row
        for (int i = 0; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            Biome biome = data.biomes[i, WorldGenerator.Instance.chunk_vertex_length - 1];

            if (biome.GetType() != initial_biome.GetType()) {
                return false;
            }
        }

        // Check left column
        for (int j = 1; j < WorldGenerator.Instance.chunk_vertex_length - 1; j++) {
            Biome biome = data.biomes[0, j];

            if (biome.GetType() != initial_biome.GetType()) {
                return false;
            }
        }

        // Check right column
        for (int j = 1; j < WorldGenerator.Instance.chunk_vertex_length - 1; j++) {
            Biome biome = data.biomes[WorldGenerator.Instance.chunk_vertex_length - 1, j];

            if (biome.GetType() != initial_biome.GetType()) {
                return false;
            }
        }

        return true;
    }
    private void getBiomeCount() {

        // Get initial biome to compare others to
        Dictionary<string, int> count = new Dictionary<string, int>();

        // Check bottom row
        for (int i = 1; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            Biome biome = data.biomes[i, 0];

            if (count.ContainsKey(biome.getName())) {
                count[biome.getName()]++;
            } else {
                count.Add(biome.getName(), 1);
            }
        }

        // Check top row
        for (int i = 0; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            Biome biome = data.biomes[i, WorldGenerator.Instance.chunk_vertex_length - 1];

            if (count.ContainsKey(biome.getName())) {
                count[biome.getName()]++;
            } else {
                count.Add(biome.getName(), 1);
            }
        }

        // Check left column
        for (int j = 1; j < WorldGenerator.Instance.chunk_vertex_length - 1; j++) {
            Biome biome = data.biomes[0, j];

            if (count.ContainsKey(biome.getName())) {
                count[biome.getName()]++;
            } else {
                count.Add(biome.getName(), 1);
            }
        }

        // Check right column
        for (int j = 1; j < WorldGenerator.Instance.chunk_vertex_length - 1; j++) {
            Biome biome = data.biomes[WorldGenerator.Instance.chunk_vertex_length - 1, j];
            if (count.ContainsKey(biome.getName())) {
                count[biome.getName()]++;
            } else {
                count.Add(biome.getName(), 1);
            }
        }

        int a = 0;
        string current_max = "";
        foreach (string s in count.Keys) {
            if (count[s] > a) {
                a = count[s];
                current_max = s;
            }
        }

        this.prodominantBiome = current_max;
        this.prodominantMaterial = WorldGenerator.Instance.biome_manager.getBiomeFromName(current_max).getTextureContainer();
    }
    private void applyMesh() {
        this.chunk = new GameObject("chunk", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
        chunk.transform.position = data.offset;
        this.meshFilter = chunk.GetComponent<MeshFilter>();
        this.meshCollider = chunk.GetComponent<MeshCollider>();
        this.meshRenderer = chunk.GetComponent<MeshRenderer>();

        meshFilter.mesh.Clear();

        meshFilter.mesh.vertices = data.vertices;
        meshFilter.mesh.triangles = data.triangles;
        meshFilter.mesh.uv = data.uv;
        meshFilter.mesh.normals = data.normals;

        meshRenderer.material.DisableKeyword("_EMISSION");
        meshRenderer.material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        meshRenderer.material.SetColor("_EmissionColor", Color.black);
        meshRenderer.material.SetFloat("_Smoothness", 0f);
        meshRenderer.material.SetFloat("_GlossMapScale", 0f);

        // If texture had to be calculated
        if (biomeMaterial == null) {

            foreach (string texture_name in data.texture_data.Keys) {
                int length = TextureReference.Instance.pixels_per_length;

                Texture2D texture = new Texture2D(length, length);
                texture.SetPixels(data.texture_data[texture_name]);
                texture.Apply();

                meshRenderer.material.SetTexture(texture_name, texture);
            }
        } else {
            foreach (string texture_name in data.texture_data.Keys) {
                int length = TextureReference.Instance.pixels_per_length;

                Texture2D texture = new Texture2D(length, length);
                texture.SetPixels(data.texture_data[texture_name]);
                texture.Apply();

                meshRenderer.material.SetTexture(texture_name, texture);
            }

            // meshRenderer.material = biomeMaterial;
        }
        meshCollider.convex = false;
        meshCollider.sharedMesh = meshFilter.sharedMesh;
        meshCollider.sharedMesh.RecalculateNormals();
        //meshCollider.sharedMesh.RecalculateBounds();

    }
    #endregion

    #region Get Biome Count
    private void GetBiomeCount() {
        Dictionary<string, int> count = new Dictionary<string, int>();

        CountBiomesInRow(0, count);
        CountBiomesInRow(WorldGenerator.Instance.chunk_vertex_length - 1, count);

        CountBiomesInColumn(0, count);
        CountBiomesInColumn(WorldGenerator.Instance.chunk_vertex_length - 1, count);

        this.prodominantBiome = FindDominantBiome(count);
        this.prodominantMaterial = WorldGenerator.Instance.biome_manager.getBiomeFromName(this.prodominantBiome).getTextureContainer();
    }
    private void CountBiomesInRow(int row, Dictionary<string, int> count) {
        for (int i = 0; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            IncrementBiomeCount(data.biomes[i, row], count);
        }
    }
    private void CountBiomesInColumn(int column, Dictionary<string, int> count) {
        for (int j = 1; j < WorldGenerator.Instance.chunk_vertex_length - 1; j++) {
            IncrementBiomeCount(data.biomes[column, j], count);
        }
    }
    private void IncrementBiomeCount(Biome biome, Dictionary<string, int> count) {
        string biomeName = biome.getName();
        count.TryGetValue(biomeName, out int currentCount);
        count[biomeName] = currentCount + 1;
    }
    private string FindDominantBiome(Dictionary<string, int> count) {
        return count.OrderByDescending(pair => pair.Value).First().Key;
    }
    #endregion

    #region class utils
    private float applyGlobalNoise(float x, float z) {
        float total = 0;

        foreach (NoiseMap map in WorldGenerator.Instance.global_noise_maps) {
            total += map.getNoiseAtPosition(x, z);
        }

        return total;
    }
    private void calculateNormals() {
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
    private void loadStructureNoise() {
        structureNoise = new List<NoiseMap>();

        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, 0.0005f);
        one.setAbsolute(true);

        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, 0.001f);
        two.setAbsolute(true);

        structureNoise.Add(one);
        structureNoise.Add(two);
    }
    private void loadStructures() {
        List<Vector2> points = new PoissonDiskSampling(WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, WorldGenerator.Instance.biome_manager.getBiomeFromName(prodominantBiome).getStructureRadius()).Sample(data.offset.x, data.offset.y);


        List<SamplePoint> samples = new List<SamplePoint>();

        foreach (Vector2 p in points) {
            Vector3 world_pos = data.offset + new Vector3(p.x, 1000, p.y);

            // Filter out if too close to biome boundary
            float blend_strength = WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(world_pos.x, world_pos.z);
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
    private float getStructureNoiseAtPoint(Vector3 world_pos) {
        float val = 0;

        foreach (NoiseMap map in structureNoise) {
            val += map.getNoiseAtPosition(world_pos.x, world_pos.z);
        }

        val /= (float)structureNoise.Count;

        return val;
    }
    #endregion

    #region Grass

    [Obsolete("No longer use whole chunk positions - now use grass chunks")]
    public void calculateGrassPositions() {
        List<Vector2> points = new PoissonDiskSampling(WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 10f).Sample(data.offset);
        Debug.Log(points.Count);

        List<Vector3> samples = new List<Vector3>();

        foreach (Vector2 p in points) {
        if (samples.Count > 1000) break;
            Vector3 world_pos = data.offset + new Vector3(p.x, 1000, p.y);

            RaycastHit hit;
            if (Physics.Raycast(world_pos, Vector3.down, out hit)) {
                samples.Add(hit.point + new Vector3(0, 5, 0));
            }
        }

        List<Matrix4x4> batch = new List<Matrix4x4>();

        foreach(Vector3 position in samples) {
            batch.Add(Matrix4x4.TRS(position, Quaternion.EulerRotation(0, 0, 0), new Vector3(1, 10, 1)));
        }

        //data.grass_positions = batch;
    }

    [Obsolete("No longer use whole chunk positions - now use grass chunks")]
    public void calculateGrassPositionsV2() {
        data.grass_batches = new List<List<Matrix4x4>>();

        List<Vector2> points = new PoissonDiskSampling(WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 20f).Sample(data.offset);

        var commands = new NativeArray<RaycastCommand>(points.Count, Allocator.TempJob);
        var results = new NativeArray<RaycastHit>(points.Count, Allocator.TempJob);

        // Create commands
        int count = 0;
        foreach(Vector2 p in points) {
            Vector3 o = (data.offset + new Vector3(p.x, 1000, p.y));

            commands[count] = new RaycastCommand(o, Vector3.down, QueryParameters.Default);

            count++;
        }

        JobHandle handle = RaycastCommand.ScheduleBatch(commands, results, 1, 1, default(JobHandle));
        handle.Complete();

        commands.Dispose();

        int added_matrices = 0;
        data.grass_batches.Add(new List<Matrix4x4>());

        foreach (var hit in results) {
            if (hit.collider == null) continue;
            if (added_matrices > 1000) {
                data.grass_batches.Add(new List<Matrix4x4>());
            }

            int hash = hit.point.GetHashCode();
            int z_roation = hash % 360;

            // Note the Vector3 position offset y = scale.z * 0.005
            data.grass_batches[data.grass_batches.Count - 1].Add(Matrix4x4.TRS(hit.point + new Vector3(0, 25, 0), Quaternion.Euler(90, 0, z_roation), new Vector3(4500, 500, 7500)));
            added_matrices++;
        }
        
        results.Dispose();

        Debug.Log("Positions calculated: " + data.grass_batches.Count);
    }
    
    
    public void calculateGrassChunks() {
        TimeLogger.Instance.grassChunkTimer.startTimer();

        GrassChunk[,] gChunks = new GrassChunk[WorldGenerator.Instance.chunk_grass_subdivisions_length, WorldGenerator.Instance.chunk_grass_subdivisions_length];

        for (int i = 0; i < WorldGenerator.Instance.chunk_grass_subdivisions_length; i++) {
            for (int j = 0; j < WorldGenerator.Instance.chunk_grass_subdivisions_length; j++) {
                gChunks[i, j] = new GrassChunk(data.offset, i * WorldGenerator.Instance.chunk_grass_subdivision_offset, j * WorldGenerator.Instance.chunk_grass_subdivision_offset);
            }
        }

        data.grass_chunks = gChunks;

        TimeLogger.Instance.grassChunkTimer.stopTimer();
    }
    public List<GrassChunk> getGrassChunksInRadius(Vector2 origin, float radius) {
        List<GrassChunk> a = new List<GrassChunk>();

        for (int i = 0; i < WorldGenerator.Instance.chunk_grass_subdivisions_length; i++) {
            for (int j = 0; j < WorldGenerator.Instance.chunk_grass_subdivisions_length; j++) {
                GrassChunk gChunk = data.grass_chunks[i, j];

                if (Vector2.SqrMagnitude(new Vector2(gChunk.world_position.x, gChunk.world_position.z) - origin) < radius * radius) {
                    a.Add(gChunk);
                }
            }
        }

        return a;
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