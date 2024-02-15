using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GrassManager : MonoBehaviour
{
    private WorldRenderer associated_renderer;

    // Color vars
    [Header("Grass Colors")]
    [SerializeField] Color color_tip;
    [SerializeField] Color color_top;
    [SerializeField] Color color_bottom;
    [SerializeField] Color color_base;
    [SerializeField] int[] color_transitions = { 5, 15, 60, 70, 85, 95 };
    [SerializeField] int load_radius = 2;
    private float load_radius_calced;
    [SerializeField] int unload_radius = 10;
    private float unload_radius_calced;
    [SerializeField] int parent_chunk_calculations_radius = 1;
    private float parent_chunk_calculations_radius_calced;
    [SerializeField] float animation_speed = 10;
    [SerializeField] int lod_multiplier;
    [SerializeField] float culling_boundary_tolerance = 0.2f;
    private int _hash_code = 0;
    private Camera main_cam;

    // Object vars
    private GrassMeshHandler mesh_hander;

    private void Awake() {
        this.associated_renderer = GetComponent<WorldRenderer>();

        this.mesh_hander = new GrassMeshHandler();
        this.main_cam = Camera.main;
    }
    private void Update() {
        this.load_radius_calced = load_radius * WorldGenerator.Instance.chunk_grass_subdivision_offset;
        this.unload_radius_calced = unload_radius * WorldGenerator.Instance.chunk_grass_subdivision_offset;
        this.parent_chunk_calculations_radius_calced = parent_chunk_calculations_radius * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST;

        //TimeLogger.Instance.grassChunkTimer.startTimer();
        List<Chunk> chunks_to_load = updateChunkCalculations();
        LoadGrassFrameV3(chunks_to_load);
        //TimeLogger.Instance.grassChunkTimer.stopTimer();
        //TimeLogger.Instance.grassChunkTimer.printMessage();
    }
    
    public void LoadGrassFrameV3(List<Chunk> chunks) {
        Vector3 player_grass_chunk_position = associated_renderer.floorToGrassChunkPosition();
        foreach (Chunk chunk in chunks) {
            foreach (GrassChunk gc in chunk.data.grass_chunks) {
                
                // Get grass chunks in range
                float distance_x = player_grass_chunk_position.x - gc.world_position.x;
                float distance_z = player_grass_chunk_position.z - gc.world_position.z;
                float distance_sqr = distance_x * distance_x + distance_z * distance_z;
                if (distance_sqr > load_radius_calced * load_radius_calced) continue;

                Vector3 viewSpacePosition = main_cam.WorldToViewportPoint(gc.world_position);
                if (!IsInCameraView(viewSpacePosition)) continue;

                foreach (List<Matrix4x4> batch in gc.grass_batches) {
                    MeshContainer mesh_container = mesh_hander.get_container(transform.position, gc, lod_multiplier);
                    for (int i = 0; i < mesh_container.mesh.subMeshCount; i++) {
                        Graphics.DrawMeshInstanced(mesh_container.mesh, i, mesh_container.material[i], batch);
                    }
                }
            }
        }
    }

    private List<Chunk> updateChunkCalculations() {
        List<Chunk> chunks_to_load = new List<Chunk>();

        // Get the player's chunk position
        Vector3 player_chunk_position = associated_renderer.floorToChunkPosition();

        // Iterate through loaded chunks
        foreach (Vector3 chunk_position in associated_renderer.loaded_chunks.Keys) {
            // Calculate distances
            float distance_x = player_chunk_position.x - chunk_position.x;
            float distance_z = player_chunk_position.z - chunk_position.z;

            // Calculate squared distance
            float distance_sqr = distance_x * distance_x + distance_z * distance_z;

            // Get the chunk at the current position
            Chunk chunk = associated_renderer.loaded_chunks[chunk_position];

            // Check if chunk should be loaded or unloaded
            if (distance_sqr <= parent_chunk_calculations_radius_calced * parent_chunk_calculations_radius_calced) {
                // Load grass if not already loaded
                if (!chunk.data.isGrassLoaded()) {
                    chunk.calculateGrassChunks();
                }

                // Add chunk to load list
                chunks_to_load.Add(chunk);

                // Enable debug highlight
                //chunk.data.debug_highlight = true;
            } else if (distance_sqr >= unload_radius_calced * unload_radius_calced) {
                // Unload grass if loaded
                if (associated_renderer.loaded_chunks[chunk_position].data.isGrassLoaded()) {
                    associated_renderer.loaded_chunks[chunk_position].unloadGrassChunks();
                }

                // Disable debug highlight
                chunk.data.debug_highlight = false;
            } else {
                // Disable debug highlight
                chunk.data.debug_highlight = false;
            }
        }

        return chunks_to_load;
    }


    private bool IsInCameraView(Vector3 viewSpacePosition) {
        // Check if view space position is within camera view frustum
        return viewSpacePosition.x >= 0 - culling_boundary_tolerance && viewSpacePosition.x <= 1 + culling_boundary_tolerance &&
               viewSpacePosition.y >= 0 - culling_boundary_tolerance && viewSpacePosition.y <= 1  + culling_boundary_tolerance &&
               viewSpacePosition.z > 0 - culling_boundary_tolerance; // Check if object is in front of the camera
    }
    void OnDrawGizmosSelected() {
        // Draw a semitransparent red cube at the transforms position
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawSphere(transform.position, load_radius_calced * 2);

        Gizmos.color = new Color(0, 1, 0, 0.2f);
        Gizmos.DrawSphere(transform.position, load_radius_calced * 2);
    }
}

public class GrassMeshHandler {
    private GameObject grass_object_lod0;
    private Mesh mesh_lod0;
    private Material[] material_lod0;

    private GameObject grass_object_lod1;
    private Mesh mesh_lod1;
    private Material[] material_lod1;

    private GameObject grass_object_lod2;
    private Mesh mesh_lod2;
    private Material[] material_lod2;

    private GameObject grass_object_lod3;
    private Mesh mesh_lod3;
    private Material[] material_lod3;

    private GameObject grass_object_lod4;
    private Mesh mesh_lod4;
    private Material[] material_lod4;

    private GameObject grass_object_lod5;
    private Mesh mesh_lod5;
    private Material[] material_lod5;

    public GrassMeshHandler() {
        this.grass_object_lod0 = Resources.Load("Grass/grass_blade_lod0.1") as GameObject;
        this.mesh_lod0 = grass_object_lod0.GetComponent<MeshFilter>().sharedMesh;
        this.material_lod0 = new Material[1] { this.grass_object_lod0.GetComponent<MeshRenderer>().sharedMaterial };

        this.grass_object_lod1 = Resources.Load("Grass/grass_blade_lod1.1") as GameObject;
        this.mesh_lod1 = grass_object_lod1.GetComponent<MeshFilter>().sharedMesh;
        this.material_lod1 = new Material[1] { this.grass_object_lod1.GetComponent<MeshRenderer>().sharedMaterial };

        this.grass_object_lod2 = Resources.Load("Grass/grass_blade_lod2.1") as GameObject;
        this.mesh_lod2 = grass_object_lod2.GetComponent<MeshFilter>().sharedMesh;
        this.material_lod2 = new Material[1] { this.grass_object_lod2.GetComponent<MeshRenderer>().sharedMaterial };

        this.grass_object_lod3 = Resources.Load("Grass/grass_blade_lod3.1") as GameObject;
        this.mesh_lod3 = grass_object_lod3.GetComponent<MeshFilter>().sharedMesh;
        this.material_lod3 = new Material[1] { this.grass_object_lod3.GetComponent<MeshRenderer>().sharedMaterial };

        this.grass_object_lod4 = Resources.Load("Grass/grass_blade_lod4.1") as GameObject;
        this.mesh_lod4 = grass_object_lod4.GetComponent<MeshFilter>().sharedMesh;
        this.material_lod4 = new Material[1] { this.grass_object_lod4.GetComponent<MeshRenderer>().sharedMaterial };

        this.grass_object_lod5 = Resources.Load("Grass/grass_blade_lod5.1") as GameObject;
        this.mesh_lod5 = grass_object_lod5.GetComponent<MeshFilter>().sharedMesh;
        this.material_lod5 = new Material[1] { this.grass_object_lod5.GetComponent<MeshRenderer>().sharedMaterial };
    }

    public Mesh getLodScaledMesh(Vector2 position, GrassChunk grass_chunk, int lod_mult) {
        float distance = Vector2.Distance(position, new Vector2(grass_chunk.world_position.x, grass_chunk.world_position.z));

        if (distance < lod_mult) return mesh_lod0;
        if (distance < 2 * lod_mult) return mesh_lod1;
        if (distance < 3 * lod_mult) return mesh_lod2;
        if (distance < 4 * lod_mult) return mesh_lod3;
        if (distance < 5 * lod_mult) return mesh_lod4;
        else return mesh_lod5;
    }
    public GameObject get_object() {
        return this.grass_object_lod0;
    }
    public MeshContainer get_container(Vector2 position, GrassChunk grass_chunk, int lod_mult) {
        int lod_mult_sqr = lod_mult * lod_mult;
        float distance = Vector2.SqrMagnitude(position - new Vector2(grass_chunk.world_position.x, grass_chunk.world_position.z));

        if (distance < lod_mult_sqr) return new MeshContainer(mesh_lod0, grass_object_lod0, material_lod0);
        if (distance < 2 * lod_mult_sqr) return new MeshContainer(mesh_lod1, grass_object_lod1, material_lod1);
        if (distance < 3 * lod_mult_sqr) return new MeshContainer(mesh_lod2, grass_object_lod2, material_lod2);
        if (distance < 4 * lod_mult_sqr) return new MeshContainer(mesh_lod3, grass_object_lod3, material_lod3);
        if (distance < 5 * lod_mult_sqr) return new MeshContainer(mesh_lod4, grass_object_lod4, material_lod4);
        else return new MeshContainer(mesh_lod5, grass_object_lod5, material_lod5);
    }


}
public struct MeshContainer {
    public Mesh mesh;
    public GameObject obj;
    public Material[] material;

    public MeshContainer(Mesh mesh, GameObject obj, Material[] material) {
        this.mesh = mesh;
        this.obj = obj;
        this.material = material;
    }
}