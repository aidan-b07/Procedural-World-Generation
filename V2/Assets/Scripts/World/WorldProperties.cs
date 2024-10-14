using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using Random = UnityEngine.Random;

public class WorldProperties

    : MonoBehaviour
{
    public static WorldProperties Instance;

    public GameObject test_object;
    // World Variables
    public int chunk_vertex_length = 64;                // Number of vertices along one length of a chunk
    public int chunk_vertex_count;                      // Total number of vertices in one chunk
    public int chunk_triangle_count;                    // Total number of triangles in one chunk
    public int[] triangles;
    public int chunk_step_size = 10;                    // The amount of world space between vertices
    public int chunk_grass_subdivisions_length = 10;    // The amount of subdivisions per length of a chunk
    public bool load_colliders = true;
    [HideInInspector] public int chunk_grass_subdivision_offset;          // The offset per division
    [HideInInspector] public int CHUNK_POS_OFFSET_CONST;                  // CONST * OFFSET = WORLDPOS
    [HideInInspector] public int CHUNK_POS_OFFSET_CONST_ABS;              // 
    [HideInInspector] public float CHUNK_POS_OFFSET_CONST_RECIP;
    [HideInInspector] public List<Chunk> loaded_chunks;                   // Stores all loaded chunks
    [Range(1,6)]
    public int lod = 6;                                 // Amount of vertices skipped on calculation
    public int map_size = 10;                           // [TEMPORARY] Number of chunks along one length of the map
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

        this.CHUNK_POS_OFFSET_CONST = (chunk_vertex_length - 1) * chunk_step_size;
        this.CHUNK_POS_OFFSET_CONST_ABS = (chunk_vertex_length * chunk_step_size);
        this.CHUNK_POS_OFFSET_CONST_RECIP = 1f / (float) CHUNK_POS_OFFSET_CONST;

        chunk_grass_subdivision_offset = CHUNK_POS_OFFSET_CONST / chunk_grass_subdivisions_length;

        calculateTriangles();

        // Load TimeLogger class for debugging
        new TimeLogger();


        new PseudoRandom();
        new PoissonDiskSampling(CHUNK_POS_OFFSET_CONST);

        biome_manager = new BiomeManager();
        //loadMap();
    }

    private void calculateTriangles() {
        int[] triangles = new int[chunk_triangle_count];

        int count = 0;

        for (int i = 0; i < chunk_vertex_length - 1; i++) {
            for (int j = 0; j < chunk_vertex_length - 1; j++) {
                int baseIndex = j + i * chunk_vertex_length;

                /*  
                 *  1/3--------4
                 *   | \__     |
                 *   |    \__  |
                 *   |       \ |
                 *   0--------2/5
                 *  
                 */

                triangles[count] = baseIndex;
                triangles[count + 1] = triangles[count + 3] = baseIndex + 1;
                triangles[count + 2] = triangles[count + 5] = baseIndex + chunk_vertex_length;

                // triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = baseIndex + 1 + chunk_vertex_length;
                // triangles[count + 5] = baseIndex + WorldGenerator.Instance.chunk_vertex_length;

                count += 6;
            }
        }

        this.triangles = triangles;
    }

    private void initialiseScript() {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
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
}
