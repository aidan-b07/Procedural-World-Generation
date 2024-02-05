using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using Random = UnityEngine.Random;

public class WorldGenerator : MonoBehaviour
{
    public static WorldGenerator Instance;

    // World Variables
    public int chunk_vertex_length = 64;                // Number of vertices along one length of a chunk
    public int chunk_vertex_count;                      // Total number of vertices in one chunk
    public int chunk_triangle_count;                    // Total number of triangles in one chunk
    public int chunk_step_size = 10;                    // The amount of world space between vertices
    public int chunk_grass_subdivisions_length = 10;    // The amount of subdivisions per length of a chunk
    public int chunk_grass_subdivision_offset;          // The offset per division
    [HideInInspector] public int chunk_texture_size;                      // The amount of pixels for the texture per chunk
    [HideInInspector] public int chunk_texture_size_squared;
    [HideInInspector] public int CHUNK_POS_OFFSET_CONST;                  // CONST * OFFSET = WORLDPOS
    [HideInInspector] public int CHUNK_POS_OFFSET_CONST_ABS;              // 
    [HideInInspector] public List<Chunk> loaded_chunks;                   // Stores all loaded chunks
    [Range(1,6)]
    public int lod = 6;                                 // Amount of vertices skipped on calculation
    public int map_size = 10;                           // [TEMPORARY] Number of chunks along one length of the map
    [HideInInspector] public List<NoiseMap> global_noise_maps;            // Stores the Noise Maps that should be always be applied
    public int seed;
    
    public BiomeManager biome_manager;

    // When doing range LOD
    // Use higher and higher step values
    // And use exponential multiplier to make them taller
    // So far away lands will be raised up and "hide" the edge of the map

    void Awake() {
        initialiseScript();

        // Calculate world variables
        chunk_vertex_count = chunk_vertex_length * chunk_vertex_length;
        chunk_triangle_count = (chunk_vertex_length - 1) * (chunk_vertex_length - 1) * 6;

        // Load TextureReference class before map loading
        new TextureReference();

        this.chunk_texture_size = WorldGenerator.Instance.chunk_vertex_length * TextureReference.pixels_per_vertex;
        this.chunk_texture_size_squared = chunk_texture_size * chunk_texture_size;

        this.CHUNK_POS_OFFSET_CONST = (chunk_vertex_length - 1) * chunk_step_size;
        this.CHUNK_POS_OFFSET_CONST_ABS = (chunk_vertex_length * chunk_step_size);

        chunk_grass_subdivision_offset = CHUNK_POS_OFFSET_CONST / chunk_grass_subdivisions_length;

        // Load TimeLogger class for debugging
        new TimeLogger();


        new PseudoRandom();
        new PoissonDiskSampling(CHUNK_POS_OFFSET_CONST);

        loadNoiseMaps();
        biome_manager = new BiomeManager();
        //loadMap();
    }

    private void initialiseScript() {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }
    private void loadMap() {
        for (int x = -map_size; x < map_size; x++) {
            for(int z = -map_size; z < map_size; z++) {
                int[] vals = getOffsetFromIndex(x, z);
                Vector3 chunk_offset = new Vector3(vals[0], 0, vals[1]);

                // ADD BNACK loaded_chunks.Add(new Chunk(chunk_offset, lod));
            }
        }

        TimeLogger.Instance.vertexTimer.printMessage();
        TimeLogger.Instance.triangleTimer.printMessage();
        TimeLogger.Instance.uvTimer.printMessage();
        TimeLogger.Instance.textureTimer.printMessage();
        TimeLogger.Instance.textureTimer_calculation.printMessage();
        TimeLogger.Instance.textureTimer_data.printMessage();
        TimeLogger.Instance.blendNoiseTimer.printMessage();
        TimeLogger.Instance.blendNoiseTimer_biome.printMessage();
        TimeLogger.Instance.blendNoiseTimer_iteration.printMessage();
    }

    // Get the world offset position from the offset index
    public int[] getOffsetFromIndex(int x, int z) {
        int[] vals = new int[2];
        vals[0] = x * CHUNK_POS_OFFSET_CONST;
        vals[1] = z * CHUNK_POS_OFFSET_CONST;

        return vals;
    }
    // Get the offset index from the world position
    public int[] getIndexFromOffset(Vector3 position) {
        int[] vals = new int[2];

        vals[0] = Mathf.FloorToInt(position.x / CHUNK_POS_OFFSET_CONST);
        vals[1] = Mathf.FloorToInt(position.z / CHUNK_POS_OFFSET_CONST);

        return vals;
    }

    private void loadNoiseMaps() {
        if (seed != null || seed == -1) {
            this.seed = Random.RandomRange(0, 9999999); //7448041
        }
        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.ValueCubic, 500f, 0.0005f);
        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 100f, 0.001f);
        NoiseMap three = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 10f, 0.005f);
        NoiseMap four = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 4000f, 0.00005f);
        //four.setAbsolute(true);
        

        global_noise_maps.Add(one);
        global_noise_maps.Add(two);
        global_noise_maps.Add(three);
        //global_noise_maps.Add(four);
    }

}
