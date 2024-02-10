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
    [SerializeField] float radius = 200;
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
        //TimeLogger.Instance.grassChunkTimer.startTimer();
        //LoadGrassFrameV3();
        //TimeLogger.Instance.grassChunkTimer.stopTimer();
        //TimeLogger.Instance.grassChunkTimer.printMessage();
    }
    
    public void LoadGrassFrameV3() {
        List<Chunk> chunks = associated_renderer.getLoadedChunksInRadius(1);

        foreach (Chunk chunk in chunks) {
            List<GrassChunk> grass_chunks_in_range = chunk.getGrassChunksInRadius(new Vector2(transform.position.x, transform.position.z), radius);

            if (grass_chunks_in_range.Count == 0) continue;

            foreach (GrassChunk gc in grass_chunks_in_range) {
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

    private bool IsInCameraView(Vector3 viewSpacePosition) {
        // Check if view space position is within camera view frustum
        return viewSpacePosition.x >= 0 - culling_boundary_tolerance && viewSpacePosition.x <= 1 + culling_boundary_tolerance &&
               viewSpacePosition.y >= 0 - culling_boundary_tolerance && viewSpacePosition.y <= 1  + culling_boundary_tolerance &&
               viewSpacePosition.z > 0 - culling_boundary_tolerance; // Check if object is in front of the camera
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