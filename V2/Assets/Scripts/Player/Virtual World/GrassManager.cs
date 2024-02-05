using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    private int _hash_code = 0;

    // Object vars
    private GameObject grass_object;
    private Mesh mesh;
    private Material[] material;

    private void Awake() {
        this.associated_renderer = GetComponent<WorldRenderer>();

        this.grass_object = Resources.Load("grass_blade") as GameObject;
        this.mesh = grass_object.GetComponent<MeshFilter>().sharedMesh;

        UpdateColorHashCode();
    }
    private void Update() {
        UpdateColorHashCode();
        this.material[0].SetFloat("_AnimationSpeed", animation_speed);
        LoadGrassFrameV3();
    }

    public void LoadGrassFrame() {
        List<Chunk> chunks = associated_renderer.getLoadedChunksInRadius(1);

        int batches = 0;

        foreach (Chunk chunk in chunks) {
            foreach (List<Matrix4x4> batch in chunk.data.grass_batches) {
                batches++;
                for (int i = 0; i < mesh.subMeshCount; i++) {
                    Graphics.DrawMeshInstanced(mesh, i, material[i], batch);
                }
            }
        }

        Debug.Log("Batches Loaded: " + batches + "\n"
            + "Av. Objects Loaded: " + batches * 1000);
    }
    public void LoadGrassFrameV2() {
        int batches = 0;

        Chunk chunk = associated_renderer.getCentreLoadedChunk();

            foreach (List<Matrix4x4> batch in chunk.data.grass_batches) {
                batches++;
                for (int i = 0; i < mesh.subMeshCount; i++) {
                    Graphics.DrawMeshInstanced(mesh, i, material[i], batch);
                }
        }

        Debug.Log("Batches Loaded: " + batches + "\n"
            + "Av. Objects Loaded: " + batches * 1000);
    }
    public void LoadGrassFrameV3() {
        int batches = 0;

        Chunk chunk = associated_renderer.getCentreLoadedChunk();

        List<GrassChunk> grass_chunks_in_range = chunk.getGrassChunksInRadius(new Vector3(transform.position.x, 0, transform.position.z), radius);

        if (grass_chunks_in_range.Count == 0) { Debug.Log("No grass chunks in radius"); return; }

        foreach (GrassChunk gc in grass_chunks_in_range) {
            foreach (List<Matrix4x4> batch in gc.grass_batches) {
                batches++;
                for (int i = 0; i < mesh.subMeshCount; i++) {
                    Graphics.DrawMeshInstanced(mesh, i, material[i], batch);
                }
            }
        }



        Debug.Log("Batches Loaded: " + batches + "\n"
            + "Av. Objects Loaded: " + batches * 1000);
    }


    #region Textures
    // Used to check grass color updates for real time editing
    private void UpdateColorHashCode() {
        var arrayHash = string.Join(string.Empty, color_transitions).GetHashCode();
        int hash_code = color_tip.GetHashCode() + color_top.GetHashCode() + color_bottom.GetHashCode() + color_base.GetHashCode() + arrayHash;

        if (hash_code != _hash_code) {
            _hash_code = hash_code;
            CalculateTexture();

        }
    }
    private void CalculateTexture() {
        Texture2D texture = new Texture2D(1, 100);

        // Tip 100-90
        // Top 90-65
        // Bottom 65-10
        // Base 10-0

        Color[] colors = { color_base, color_bottom, color_bottom, color_top, color_top, color_tip };

        for (int j = 0; j < 100; j++) {
            Color pixelColor = colors[0];  // Default to the first color

            for (int i = 0; i < color_transitions.Length - 1; i++) {
                if (j >= color_transitions[i] && j < color_transitions[i + 1]) {
                    float t = (j - color_transitions[i]) / (float)(color_transitions[i + 1] - color_transitions[i]);
                    pixelColor = Color.Lerp(colors[i], colors[i + 1], t);
                    break;
                }
            }

            texture.SetPixel(1, j, pixelColor);
        }

        texture.Apply();

        MeshRenderer meshRenderer = this.grass_object.GetComponent<MeshRenderer>();
        Material new_material = new Material(meshRenderer.sharedMaterial);
        new_material.mainTexture = texture;
        this.material = new Material[1] { new_material };
    }
    #endregion
}
