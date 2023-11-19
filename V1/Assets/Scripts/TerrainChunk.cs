using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using UnityEngine;
using UnityEngine.UIElements;
using Color = UnityEngine.Color;

public class TerrainChunk : MonoBehaviour
{
    public GameObject point;
    public MeshFilter meshFilter;
    private int chunk_size;
    public Vector3 chunk_offset;

    private WorldGeneration worldGen_script;

    // Chunk vars
    private int length;
    private float[,] height_map;

    private Texture2D texture;
    private int texture_lod = 5;

    public void Init (int chunk_size, Vector3 chunk_offset, WorldGeneration worldGen_script, int length) {
        this.point = worldGen_script.testing_point;

        this.chunk_size = chunk_size;
        this.chunk_offset = chunk_offset;
        this.worldGen_script = worldGen_script;
        this.length = length;

        texture = new Texture2D(length, length);
        height_map = new float[length, length];

        // Height map vectors

        Vector3[] verticies = calculateVertices();
        int[] triangles = calculateTriangles();
        calculateTexture();

        //if (verticies.Length != triangles.Length) Debug.Log("Vertices and Triangles mismatched! Ratio - " + verticies.Length + " : " + triangles.Length);

        meshFilter.mesh.Clear();
        meshFilter.mesh.vertices = verticies;
        meshFilter.mesh.triangles = triangles;
        //meshFilter.mesh.uv = calculateUv();
        meshFilter.mesh.uv = verticies.Select(v => new Vector2((float) (v.z / length), (float) (v.x / length))).ToArray();
        meshFilter.mesh.RecalculateNormals();

        gameObject.GetComponent<MeshRenderer>().material.mainTexture = texture;
       }


    // Update is called once per frame
    public void updateChunk() {
        Vector3[] verticies = calculateVertices();
        meshFilter.mesh.vertices = verticies;
        meshFilter.mesh.RecalculateNormals();
    }

    private Vector3[] calculateVertices() {
        Vector3[] verticies = new Vector3[length * length];
     
        int count = 0;

        for (int x = 0; x < length; x++) {
            for (int z = 0; z < length; z++) {
                float x_pos = x / worldGen_script.lod;
                float z_pos = z / worldGen_script.lod;

                Vector2 position = new Vector2(x_pos, z_pos);

                float y_pos = calculateNoise(position, chunk_offset);
                Debug.Log(y_pos);

                Biome biome = calculateBiome(position, chunk_offset);
                y_pos = biome.AdaptVertex(y_pos, x + (int) chunk_offset.x, z + (int) chunk_offset.z, worldGen_script);

                height_map[x, z] = y_pos;

                Vector3 vertex = new Vector3(x_pos, y_pos * worldGen_script.max_height, z_pos);
                
                /*
                GameObject obj = GameObject.Instantiate(point);
                obj.transform.SetParent(this.gameObject.transform, false);
                obj.transform.SetLocalPositionAndRotation(vertex, obj.transform.rotation);
                obj.GetComponent<Renderer>().material.color = getColor(y_pos);
                */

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
       return worldGen_script.biome_map.getBiomeAtPoint(point + new Vector2(chunk_offset.x, chunk_offset.z));
    }
    private void calculateTexture() {
        Color[] pixels = new Color[length * length];

        for(int z = 0; z < length; z++) {
            for(int x = 0; x < length; x++) {
                float height = height_map[x, z];

                //Debug.Log(height);
                pixels[z + x * length] = getColor(height);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
    }

    private Color getColor(float height) {

        if (height < 0) {
            return Color.black;
        } else if (height >= 0f && height < 2.5f) {
            return Color.green;
        } else if (height >= 2.5f && height < 5f) {
            return Color.gray;
        } else {
            return Color.white;
        }
    }
}
