using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveScript : MonoBehaviour
{
    public MeshFilter mesh_filter;
    public MeshCollider mesh_collider;
    public float speed = 30f;
    public float amplitude = 10f;

    private FastNoiseLite noise0;
    private FastNoiseLite noise;
    private FastNoiseLite noise_2;

    public void Init() {
        mesh_filter = GetComponent<MeshFilter>();

        noise0 = new FastNoiseLite();
        noise0.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
        noise0.SetFrequency(0.005f * 2f);
        noise0.SetSeed(Random.Range(1, 100000000));

        noise = new FastNoiseLite();
        noise.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
        noise.SetFrequency(0.02f * 2f);
        noise.SetSeed(Random.Range(1, 100000000));

        noise_2 = new FastNoiseLite();
        noise_2.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
        noise_2.SetFrequency(0.01f * 2f);
        noise_2.SetSeed(Random.Range(1, 100000000));
    }

    // Update is called once per frame
    void Update()
    {
        Vector3[] vertices = calculateVertices();
        int[] trianges = calculateTriangles();

        mesh_filter.mesh.Clear();
        mesh_filter.mesh.vertices = vertices;
        mesh_filter.mesh.triangles = trianges;
        mesh_filter.mesh.RecalculateNormals();

        // Assign the mesh to the Mesh Collider
        mesh_collider.sharedMesh = mesh_filter.sharedMesh;

        // Optionally, recalculate the collider bounds
        mesh_collider.sharedMesh.RecalculateBounds();
    }

    private Vector3[] calculateVertices() {

        // Create vertex array
        Vector3[] verticies = new Vector3[(int) (WavesManager.vertex_length * WavesManager.vertex_length)];

        int count = 0;
        //Vector2 uv = new Vector2();

        // Iterating up the z axis before the x
        for (int x = 0; x < WavesManager.vertex_length; x++) {
            for (int z = 0; z < WavesManager.vertex_length; z++) {

                // Calculate local X, Z positions of the chunk
                float x_pos = x;
                float z_pos = z;

                float y_pos = noise0.GetNoise(x_pos + Time.fixedTime * speed, z_pos + Time.fixedTime * speed);
                y_pos += noise.GetNoise(x_pos + Time.fixedTime * speed * 4f, z_pos + Time.fixedTime * speed * 2f) * 0.5f;
                y_pos += noise_2.GetNoise(x_pos + Time.fixedTime * speed * -4f, z_pos + Time.fixedTime * speed * -4f) * 0.25f;
                y_pos /= 3;

                // Actual vertex
                Vector3 vertex = new Vector3(x_pos, y_pos * amplitude, z_pos);

                verticies[count] = vertex;
                count++;
            }
        }

        return verticies;
    }
    private int[] calculateTriangles() {
        // Generate triangles
        int[] triangles = new int[(int)((WavesManager.vertex_length - 1) * (WavesManager.vertex_length - 1) * 6)];


        int count = 0;

        for (int z = 0; z < WavesManager.vertex_length - 1f; z++) {
            for (int x = 0; x < WavesManager.vertex_length - 1f; x++) {
                int baseIndex = (int)(x + z * WavesManager.vertex_length);

                // First triangle
                triangles[count] = baseIndex;
                triangles[count + 1] = baseIndex + 1;
                triangles[count + 2] = (int)(baseIndex + WavesManager.vertex_length);

                // Second triangle
                triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = (int)(baseIndex + WavesManager.vertex_length + 1);
                triangles[count + 5] = (int)(baseIndex + WavesManager.vertex_length);

                count += 6; // Move to the next set of triangles
            }
        }

        return triangles;
    }
}
