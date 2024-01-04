using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public static WorldGenerator Instance;

    // World Variables
    public int chunk_vertex_length = 64;                // Number of vertices along one length of a chunk 
    public int chunk_vertex_count;                      // Total number of vertices in one chunk
    public int chunk_triangle_count;                    // Total number of triangles in one chunk
    public int chunk_step_size = 10;                    // The amount of world space between vertices
    [Range(1,6)]
    public int lod = 6;                                 // Amount of vertices skipped on calculation
    public int map_size = 10;                           // [TEMPORARY] Number of chunks along one length of the map
    public List<NoiseMap> global_noise_maps;            // Stores the Noise Maps that should be always be applied
    public int seed;
    
    public BiomeManager biome_manager;


    void Awake() {
        initialiseScript();

        // Calculate world variables
        chunk_vertex_count = chunk_vertex_length * chunk_vertex_length;
        chunk_triangle_count = (chunk_vertex_length - 1) * (chunk_vertex_length - 1) * 6;

        // Load TimeLogger class for debugging
        new TimeLogger();

        // Load TextureReference class before map loading
        new TextureReference();

        loadNoiseMaps();
        biome_manager = new BiomeManager();
        loadMap();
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
        for (int x = 0; x < map_size; x++) {
            for(int z = 0; z < map_size; z++) {
                Vector3 chunk_offset = new Vector3(x * (chunk_vertex_length - 1) * chunk_step_size, 0, z * (chunk_vertex_length - 1) * chunk_step_size);

                new Chunk(chunk_offset, lod);
            }
        }

        TimeLogger.Instance.vertexTimer.printMessage();
        TimeLogger.Instance.triangleTimer.printMessage();
        TimeLogger.Instance.uvTimer.printMessage();
        TimeLogger.Instance.textureTimer.printMessage();
        TimeLogger.Instance.textureTimer_calculation.printMessage();
        TimeLogger.Instance.textureTimer_data.printMessage();
    }
    private void loadNoiseMaps() {
        if (seed != null || seed == -1) {
            this.seed = Random.RandomRange(0, 9999999); //7448041
        }
        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.ValueCubic, 500f, 0.0005f);
        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 100f, 0.001f);
        NoiseMap three = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 10f, 0.005f);
        

        global_noise_maps.Add(one);
        global_noise_maps.Add(two);
        global_noise_maps.Add(three);
    }
    
}
