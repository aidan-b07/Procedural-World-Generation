using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Threading;
using System;

public class Chunk : MonoBehaviour
{
    public ChunkData data;
    public MeshFilter meshFilter;
    public MeshCollider meshCollider;
    public MeshRenderer meshRenderer;

    private Material biomeMaterial = null;
    private string prodominantBiome;
    private TextureContainer prodominantMaterial;

    public Chunk(Vector3 offset, int lod) {
        data = new ChunkData(offset, lod);

        // Thread triangle_thread = new Thread(calculateTriangles);
        // triangle_thread.Start();

        calculateVertices();
        calculateTriangles();
        calculateUv();
        calculateTextureV3();
        applyMesh();


    }

    private void calculateVertices() {
        #region TimeLog
        TimeLogger.Instance.vertexTimer.startTimer();
        #endregion

        Vector3[] vertices = new Vector3[WorldGenerator.Instance.chunk_vertex_count];
        data.local_noise = new float[WorldGenerator.Instance.chunk_vertex_length, WorldGenerator.Instance.chunk_vertex_length];
        data.biomes = new Biome[WorldGenerator.Instance.chunk_vertex_length, WorldGenerator.Instance.chunk_vertex_length];

        int count = 0;

        for(int i = 0; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            for(int j = 0; j < WorldGenerator.Instance.chunk_vertex_length; j++) {
                // The local x + z positions of the vertex
                float x = i * WorldGenerator.Instance.chunk_step_size;
                float z = j * WorldGenerator.Instance.chunk_step_size;

                // The global x + z positions of the vertex
                float x_global = x + data.offset.x;
                float z_global = z + data.offset.z;

                // Local y position
                float y = applyGlobalNoise(x, z);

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
                triangles[count + 1] = baseIndex + 1;
                triangles[count + 2] = baseIndex + WorldGenerator.Instance.chunk_vertex_length;

                triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = baseIndex + 1 + WorldGenerator.Instance.chunk_vertex_length;
                triangles[count + 5] = baseIndex + WorldGenerator.Instance.chunk_vertex_length;

                count += 6;
            }
        }

        data.triangles = triangles;

        #region TimeLog
        TimeLogger.Instance.triangleTimer.stopTimer();
        #endregion
    }
    private void calculateUv() {
        #region TimeLog
        TimeLogger.Instance.uvTimer.startTimer();
        #endregion

        Vector2[] uv = new Vector2[data.vertices.Length];

        int count = 0;
        foreach(Vector3 v in data.vertices) {
            uv[count] = new Vector2((float) (v.x / (WorldGenerator.Instance.chunk_vertex_length * WorldGenerator.Instance.chunk_step_size)), (float)(v.z / (WorldGenerator.Instance.chunk_vertex_length * WorldGenerator.Instance.chunk_step_size)));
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
 
        // If all vertex lengths have max blend, use same material
        if(checkEdgeStrength()) {
            this.biomeMaterial = data.biomes[0, 0].getTextureContainer().material;

            #region TimeLog
            TimeLogger.Instance.textureTimer.stopTimer();
            #endregion

            return;
        }

        // If not, do this

        // Get prodominant biome
        getBiomeCount();

        int size = WorldGenerator.Instance.chunk_vertex_length * TextureReference.pixels_per_vertex;
        int sizeSq = size * size;

        Dictionary<string, Color[]> texture_pixels = new Dictionary<string, Color[]>();//= prodominantMaterial.map_values;
               
        for (int i = 0; i < WorldGenerator.Instance.chunk_vertex_length; i++) {
            for (int j = 0; j < WorldGenerator.Instance.chunk_vertex_length; j++) {
                // texture.SetPixel(i, j, data.biomes[i, j].calculateTextureAtPoint(data.local_noise[i, j]));

                Biome biome = data.biomes[i, j];
                //if (biome.getName().Equals(prodominantBiome)) continue;
                float y_position = data.vertices[i + j * WorldGenerator.Instance.chunk_vertex_length].y;

                for(int k = 0; k < TextureReference.pixels_per_vertex; k++) {
                    for(int l = 0; l < TextureReference.pixels_per_vertex; l++) {
                        int pixel_x = i * TextureReference.pixels_per_vertex + k;
                        int pixel_y = j * TextureReference.pixels_per_vertex + l;

                        #region TimeLog
                        TimeLogger.Instance.textureTimer_calculation.startTimer();
                        #endregion

                        // Get a pixel for each map
                        Dictionary<string, Color> texture_data = biome.calculateTextureAtPoint(y_position, pixel_x, pixel_y);

                        // For each map
                        foreach (string texture_name in texture_data.Keys) {

                            // If the final material map doesn't already contain the texture type
                            if(!texture_pixels.ContainsKey(texture_name)) {
                                texture_pixels.Add(texture_name, new Color[sizeSq]);
                            }

                            // Get the current state of the map
                            Color[] current_texture_pixels = texture_pixels[texture_name];
                            // Add new pixel
                            current_texture_pixels[pixel_x + pixel_y * size] = texture_data[texture_name];

                            texture_pixels[texture_name] = current_texture_pixels;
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

            if(biome.GetType() != initial_biome.GetType()) {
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

            if(count.ContainsKey(biome.getName())) {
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
        GameObject chunk = new GameObject("chunk", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
        chunk.transform.position = data.offset;
        this.meshFilter = chunk.GetComponent<MeshFilter>();
        this.meshCollider = chunk.GetComponent<MeshCollider>();
        this.meshRenderer = chunk.GetComponent<MeshRenderer>();

        meshFilter.mesh.Clear();

        meshFilter.mesh.vertices = data.vertices;
        meshFilter.mesh.triangles = data.triangles;
        meshFilter.mesh.uv = data.uv;
        meshFilter.mesh.RecalculateNormals();

        meshRenderer.material.DisableKeyword("_EMISSION");
        meshRenderer.material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        meshRenderer.material.SetColor("_EmissionColor", Color.black);

        // If texture had to be calculated
        if (biomeMaterial == null) {
            Debug.Log(data.encodedBiomes());

            foreach(string texture_name in data.texture_data.Keys) {
                int length = TextureReference.Instance.pixels_per_length;

                Texture2D texture = new Texture2D(length, length);
                texture.SetPixels(data.texture_data[texture_name]);
                texture.Apply();

                meshRenderer.material.SetTexture(texture_name, texture);
            }
        } else {
            meshRenderer.material = biomeMaterial;
        }
        meshCollider.convex = true;
        meshCollider.sharedMesh = meshFilter.sharedMesh;
        meshCollider.sharedMesh.RecalculateBounds();
    }
    private float applyGlobalNoise(float x, float z) {
        float total = 0;

        foreach(NoiseMap map in WorldGenerator.Instance.global_noise_maps) {
            total += map.getNoiseAtPosition(data.offset.x + x, data.offset.z + z);
        }

        return total;
    }
}
