using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WorldGeneration : MonoBehaviour {
    // Object vars
    public MeshFilter meshFilter;
    public GameObject testing_point;
    public GameObject chunk_prefab;

    // Map vars
    public int lod = 1;
    public float max_height = 100;
    public static int chunk_vertex_length;
    public static int chunk_vertex_area;

    public int map_size = 5;
    public static int chunk_size = 64;
    public List<TerrainChunk> loadedChunks = new List<TerrainChunk>();
    public List<NoiseMap> noiseMaps = new List<NoiseMap>();
    public List<Biome> biomes = new List<Biome>();
    public BiomeMap biome_map;

    void Start() {

        chunk_vertex_length = (chunk_size + 1) * lod;
        chunk_vertex_area = chunk_vertex_length * chunk_vertex_length;

        // Init biome map
        biome_map = new BiomeMap(this);

        // Generate chunks around player
        for (int x = 0; x < map_size; x++) { 
            for(int z = 0; z < map_size; z++) {
                Vector3 offset = new Vector3(x * chunk_size, 0, z * chunk_size);

                loadChunk(offset);
            }
        }
    }

    public void loadChunk(Vector3 offset) {
        GameObject chunk = GameObject.Instantiate(chunk_prefab, offset, chunk_prefab.transform.rotation);
        TerrainChunk chunk_script = chunk.GetComponent<TerrainChunk>();
        chunk_script.Init(offset, this);
        chunk.transform.SetParent(gameObject.transform, true);
        loadedChunks.Add(chunk_script);

        Debug.Log("A");
    }
}
