using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using Color = UnityEngine.Color;

public class TerrainChunk : MonoBehaviour
{
    public MeshFilter meshFilter;
    public MeshCollider meshCollider;
    public Vector3 chunk_offset;

    private WorldGeneration worldGen_script;

    // Chunk vars
    private float[,] height_map;
    private float scale = 0.1f;

    private Texture2D texture;
    private int texture_lod = 5;

    private Dictionary<Vector3, int> vertices_dict = new Dictionary<Vector3, int>();

    public void Init (Vector3 chunk_offset, WorldGeneration worldGen_script) {
        gameObject.layer = 3;

        this.chunk_offset = chunk_offset;
        this.worldGen_script = worldGen_script;

        texture = new Texture2D(WorldGeneration.chunk_vertex_length, WorldGeneration.chunk_vertex_length);
        height_map = new float[WorldGeneration.chunk_vertex_length, WorldGeneration.chunk_vertex_length];

        // Calculate mesh vars
        Vector3[] verticies = calculateVertices();
        int[] triangles = calculateTriangles();

        meshFilter.mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        meshFilter.mesh.Clear();
        meshFilter.mesh.vertices = verticies;
        meshFilter.mesh.triangles = triangles;

        // Here we need to find the magnitude of the distance between vertices as a percentage
        // Total length is the length of a wrap around of the plane
        meshFilter.mesh.uv = verticies.Select(v => new Vector2((float) (v.z / WorldGeneration.chunk_vertex_length), (float) (v.x / WorldGeneration.chunk_vertex_length))).ToArray();
        meshFilter.mesh.RecalculateNormals();

        // Assign the mesh to the Mesh Collider
        meshCollider.sharedMesh = meshFilter.sharedMesh;

        // Optionally, recalculate the collider bounds
        meshCollider.sharedMesh.RecalculateBounds();

        gameObject.GetComponent<MeshRenderer>().material.mainTexture = texture;

        generate_structures();
       }

    private Vector3[] calculateVertices() {

        // Create vertex array
        Vector3[] verticies = new Vector3[WorldGeneration.chunk_vertex_area];
     
        int count = 0;
        Color[] pixels = new Color[WorldGeneration.chunk_vertex_area];
        //Vector2 uv = new Vector2();

        // Iterating up the z axis before the x
        for (int x = 0; x < WorldGeneration.chunk_vertex_length; x++) {
            for (int z = 0; z < WorldGeneration.chunk_vertex_length; z++) {

                // Calculate local X, Z positions of the chunk
                float x_pos = x / (float) worldGen_script.lod;
                float z_pos = z / (float) worldGen_script.lod;

                Vector2 position = new Vector2(x_pos, z_pos);

                // Adapt ypos to biome noise maps
                Biome biome = worldGen_script.biome_map.getBiomeAtPoint((x_pos + chunk_offset.x), (z_pos + chunk_offset.z));
                float y_pos = biome.AdaptVertex(0f, (int)x_pos + (int)chunk_offset.x, (int)z_pos + (int)chunk_offset.z);

                // Save y_pos
                height_map[x, z] = y_pos;

                // Calculate texture pixel
                pixels[z + x * WorldGeneration.chunk_vertex_length] = biome.getPixelAtPoint(x, z, y_pos); // Should be able to change to pixels[count]

                // Actual vertex
                Vector3 vertex = new Vector3(x_pos, y_pos * worldGen_script.max_height, z_pos);

                verticies[count] = vertex;
                count++;
            }
        }

        this.texture.SetPixels(pixels);
        this.texture.Apply();


        return verticies;
    }
    private int[] calculateTriangles() {
        // Generate triangles
        int[] triangles = new int[(WorldGeneration.chunk_vertex_length - 1) * (WorldGeneration.chunk_vertex_length - 1) * 6];//[(length - 1) * (length - 1) * 6];
        
        int count = 0;

        for (int x = 0; x < WorldGeneration.chunk_vertex_length - 1; x++) {
            for (int z = 0; z < WorldGeneration.chunk_vertex_length - 1; z++) {
                int baseIndex = z + x * WorldGeneration.chunk_vertex_length;

                
  

                // First triangle
                triangles[count] = baseIndex;
                triangles[count + 1] = baseIndex + 1;
                triangles[count + 2] = baseIndex + WorldGeneration.chunk_vertex_length;

                // Second triangle
                triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = baseIndex + WorldGeneration.chunk_vertex_length + 1;
                triangles[count + 5] = baseIndex + WorldGeneration.chunk_vertex_length;

                count += 6; // Move to the next set of triangles
            }
        }

        return triangles;
    }

    private Biome getBiomeAt(Vector2 point, Vector3 chunk_offset) {
       return worldGen_script.biome_map.getBiomeAtPoint(point + new Vector2(chunk_offset.x, chunk_offset.z));
    }

    private void generate_structures() {
        for (int x = 0; x < WorldGeneration.chunk_vertex_length / 128f; x++) {
            for (int z = 0; z < WorldGeneration.chunk_vertex_length / 128f; z++) {
                float x_pos = 128f * x / worldGen_script.lod;
                float z_pos = 128f * z / worldGen_script.lod;
                float y_pos = height_map[x, z];

                Biome biome = getBiomeAt(new Vector2(x_pos, z_pos), chunk_offset);
                biome.generateStructureAtPoint(x_pos, y_pos, z_pos, chunk_offset);
            }
        }
    }

    public static Vector3 raycast_downwards(float x, float z) {
        Ray ray = new Ray(new Vector3(x, 100, z), Vector3.down);

        if(Physics.Raycast(ray, out RaycastHit hit, maxDistance: 100f, layerMask: 1<<3)) {
            return hit.transform.position;
        }

        return Vector3.zero;
    }
}
