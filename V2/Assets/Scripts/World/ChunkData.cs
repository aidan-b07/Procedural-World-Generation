using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkData
{
    // Chunk fundumentals
    public Vector3 offset;
    public Vector3[] vertices;
    public int[] triangles;
    public Vector2[] uv;
    public Vector3[] normals;
    public Biome[,] biomes;
    public float[,] local_noise;        // Stores the noise calculated excluding the global noise. Useful for textures
    public bool isLoaded = false;
    public bool debug_highlight = false;

    // Structures + foliage
    public List<List<Matrix4x4>> grass_batches;   // Stores the positions for grass
    public GrassChunk[,] grass_chunks;
    public List<SamplePoint> structures = new List<SamplePoint>();

    // Texture variables
    public Dictionary<string, Color[]> texture_data;

    public int lod;

    public ChunkData(Vector3 offset, int lod) {
        this.offset = offset;
        this.lod = lod;
        this.triangles = WorldProperties.Instance.triangles;
    }
    public Vector3 getVertexAtLocalPoint(int i, int j) {
        return vertices[i * WorldProperties.Instance.chunk_vertex_length + j];
    }

    public string encodedBiomes() {
        string s = "";

        for(int i = 0; i < WorldProperties.Instance.chunk_vertex_length; i++) {
            for(int j = 0; j < WorldProperties.Instance.chunk_vertex_length; j++) {
                s += biomes[i, j].getName().ToCharArray()[0];
            }
        }

        return s;
    }

    public bool isGrassLoaded() {
        if (grass_chunks == null) return false;
        return true;
    }
}
