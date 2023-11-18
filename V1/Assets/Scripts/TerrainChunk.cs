using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using UnityEngine;


public class TerrainChunk : MonoBehaviour
{
    public MeshFilter meshFilter;
    private int chunk_size;
    public Vector3 chunk_offset;

    private WorldGeneration worldGen_script;

    // Chunk vars
    private int length;
    private float[] height_map;

    private Texture2D texture;

    public void Init (int chunk_size, Vector3 chunk_offset, WorldGeneration worldGen_script) {
        this.chunk_size = chunk_size;
        this.chunk_offset = chunk_offset;
        this.worldGen_script = worldGen_script;

        length = (int)(chunk_size * worldGen_script.lod + worldGen_script.lod);

        texture = new Texture2D(length, length);
        height_map = new float[length * length];

        // Height map vectors

        Vector3[] verticies = calculateVertices();
        int[] triangles = calculateTriangles();

        //if (verticies.Length != triangles.Length) Debug.Log("Vertices and Triangles mismatched! Ratio - " + verticies.Length + " : " + triangles.Length);

        meshFilter.mesh.Clear();
        meshFilter.mesh.vertices = verticies;
        meshFilter.mesh.triangles = triangles;
        meshFilter.mesh.uv = verticies.Select(v => new Vector2(v.x, v.y) / v.magnitude).ToArray();
        meshFilter.mesh.RecalculateNormals();

       }


    // Update is called once per frame
    public void updateChunk() {
        Vector3[] verticies = calculateVertices();
        meshFilter.mesh.vertices = verticies;
        meshFilter.mesh.RecalculateNormals();
    }

    private Vector3[] calculateVertices() {
        Vector3[] verticies = new Vector3[length * length];
        //Vector2[] vector_uv = new Vector2[length * length];
        

        float noise_const = (float) 1 / (chunk_size * worldGen_script.map_size);

        int count = 0;

        for (int x = 0; x < length; x++) {
            for (int z = 0; z < length; z++) {
                float x_pos = x / worldGen_script.lod;
                float z_pos = z / worldGen_script.lod;
                float y_pos = calculateNoise(new Vector2(x_pos, z_pos), chunk_offset);

                Biome biome = calculateBiome(new Vector2(x_pos, z_pos), chunk_offset);
                y_pos = y_pos * biome.amplitude_multiplier;

                height_map[count] = y_pos;

                //vector_uv[count] = new Vector2(x_pos, z_pos);

                Vector3 vertex = new Vector3(x_pos, y_pos * worldGen_script.max_height, z_pos);
                verticies[count] = vertex;
                count++;
            }
        }

        return verticies;
    }
    private int[] calculateTriangles() {
        // Generate triangles
        int[] triangles = new int[(length - 1) * (length - 1) * 6];
        
        int count = 0;

        for (int z = 0; z < length - 1; z++) {
            for (int x = 0; x < length - 1; x++) {
                int baseIndex = x + z * length;

                // First triangle
                triangles[count] = baseIndex;
                triangles[count + 1] = baseIndex + 1;
                triangles[count + 2] = baseIndex + length;

                // Second triangle
                triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = baseIndex + length + 1;
                triangles[count + 5] = baseIndex + length;

                count += 6; // Move to the next set of triangles
            }
        }

        return triangles;
    }
    private float calculateNoise(Vector2 point, Vector3 chunk_offset) {
        float y_pos = 0;
        Vector2 position = point + new Vector2(chunk_offset.x, chunk_offset.z);

        foreach(NoiseMap map in worldGen_script.noiseMaps) {
            y_pos += map.get_height_at_point(position);
        }

        float average = y_pos / worldGen_script.noiseMaps.Count;
        
        return average;
    }

    private Biome calculateBiome(Vector2 point, Vector3 chunk_offset) {
        float map_val = worldGen_script.biome_map.get_height_at_point(point + new Vector2(chunk_offset.x, chunk_offset.z));

        if (map_val < -.066) {
            return worldGen_script.biomes.ElementAt(0);
        } else if (map_val >= -.66 && map_val <= 0.33) {
            return worldGen_script.biomes.ElementAt(1);
        } else return worldGen_script.biomes.ElementAt(2);
    }
}
