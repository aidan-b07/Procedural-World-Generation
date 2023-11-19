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
    public int lod = 10;
    public float max_height = 100;
    public float step_size = 1f;

    public int map_size = 5;
    public int chunk_size = 32;
    private List<GameObject> chunks = new List<GameObject>();
    public List<NoiseMap> noiseMaps = new List<NoiseMap>();
    public List<Biome> biomes = new List<Biome>();
    public BiomeMap biome_map;

    public Texture2D texture;
    public Color[] texture_pixels;

    void Start() {
        float x_seed = UnityEngine.Random.Range(1, 100000000);
        float z_seed = UnityEngine.Random.Range(1, 100000000);

        int texture_size = chunk_size * map_size;
        texture = new Texture2D(texture_size, texture_size);
        texture_pixels = new Color[texture_size * texture_size];

        step_size = 1 / lod;

        noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.005f, 0, this, true));
        noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.01f, 1, this, true));
        noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Value, 0.02f, 2, this, true));

        biome_map = new BiomeMap(this);
        biomes.Add(new Plains_Biome());
        biomes.Add(new Mountains_Biome());
        biomes.Add(new Ocean_Biome());
        biomes.Add(new Wasteland_Biome());
        biome_map.generateTexture();

        int chunk_vertex_length = (int)(chunk_size * lod + lod);

        for (int x = 0; x < map_size; x++) { 
            for(int z = 0; z < map_size; z++) {
                Vector3 offset = new Vector3(x * chunk_size, 0, z * chunk_size);

                GameObject chunk = GameObject.Instantiate(chunk_prefab, offset, chunk_prefab.transform.rotation);
                chunk.GetComponent<TerrainChunk>().Init(chunk_size, offset, this, chunk_vertex_length);
                chunk.transform.SetParent(gameObject.transform, true);
                chunks.Add(chunk);
            }
        }
    }


    private int chunk_count = 0;
    void Update() {
        //chunks.ElementAt(chunk_count).GetComponent<TerrainChunk>().updateChunk();
        //chunk_count++;
        //if (chunk_count == chunks.Count) chunk_count = 0;
    }
}
