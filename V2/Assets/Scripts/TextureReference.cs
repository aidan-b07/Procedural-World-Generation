using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TextureReference : MonoBehaviour
{
    public static TextureReference Instance;
    public const int pixels_per_vertex = 10;
    public int pixels_per_length;

    public TextureContainer stone_container;
    public TextureContainer sand_desert_container;
    public TextureContainer grass_plains_container;

    public TextureReference() {
        initialiseScript();
        loadMaterials();
    }
    private void initialiseScript() {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }
    private void loadMaterials() {
        this.pixels_per_length = WorldGenerator.Instance.chunk_vertex_length * pixels_per_vertex;

        this.stone_container = new TextureContainer(Resources.Load("Materials/stone_material") as Material);
        this.sand_desert_container = new TextureContainer(Resources.Load("Materials/sand_desert_material") as Material);
        this.grass_plains_container = new TextureContainer(Resources.Load("Materials/grass_plains_material") as Material);
    }
}
