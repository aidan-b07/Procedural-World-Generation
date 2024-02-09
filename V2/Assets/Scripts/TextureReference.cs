using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TextureReference : MonoBehaviour
{
    public static TextureReference Instance;
    public const int pixels_per_vertex = 5;
    public int pixels_per_length;

    public TextureContainer stone_container;
    public TextureContainer sand_desert_container;
    public TextureContainer grass_plains_container;
    public TextureContainer snow_container;
    public TextureContainer dirt_container;

    public List<string> map_names;
    public Dictionary<string, Color32> default_values;
    public Dictionary<string, Texture2D> default_textures;

    public TextureReference() {
        initialiseScript();

this.map_names = new List<string>() { "_BaseMap" };//{ "_BumpMap", "_MetallicGlossMap", "_ParallaxMap", "_OcclusionMap", "_EmissionMap", "_DetailMask", "_DetailAlbedoMap", "_DetailNormalMap" };

        loadMaterials();

        

        this.default_values = new Dictionary<string, Color32>();
            this.default_values.Add("_BumpMap", new Color(0.5f, 0.5f, 1));
            this.default_values.Add("_MetallicGlossMap", new Color(0.5f, 0.5f, 0.5f));
            this.default_values.Add("_ParallaxMap", new Color(0.5f, 0.5f, 0.5f));
            this.default_values.Add("_OcclusionMap", new Color(1, 1, 1));
            this.default_values.Add("_EmissionMap", new Color(0, 0, 0));
            this.default_values.Add("_DetailMask", new Color(1, 1, 1));
        this.default_values.Add("_DetailAlbedoMap", new Color(1, 1, 1));
            this.default_values.Add("_DetailNormalMap", new Color(0.5f, 0.5f, 1f));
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
        this.snow_container = new TextureContainer(Resources.Load("Materials/snow") as Material);
        this.dirt_container = new TextureContainer(Resources.Load("Materials/dirt_material") as Material);
    }

    public Dictionary<string, Color32> lerpTexture(Dictionary<string, Color32> texture_1, Dictionary<string, Color32> texture_2, float texture_1_amount) {

        Dictionary<string, Color32> new_values = new Dictionary<string, Color32>();

        foreach (string s in map_names) {
            Color32 colour_1 = texture_1[s];
            Color32 colour_2 = texture_2[s];

            if(colour_1.Equals(colour_2)) {
                new_values[s] = colour_1;
                continue;
            }

            new_values[s] = Color.Lerp(colour_1, colour_2, texture_1_amount);
        }

        return new_values;
    }
    public Color32 GetPixelBilinear(Texture2D texture, float uvX, float uvY) {
        int x = Mathf.FloorToInt(uvX * (texture.width - 1));
        int y = Mathf.FloorToInt(uvY * (texture.height - 1));

        float u = uvX * (texture.width - 1) - x;
        float v = uvY * (texture.height - 1) - y;

        Color c00 = texture.GetPixel(x, y);
        Color c10 = texture.GetPixel(x + 1, y);
        Color c01 = texture.GetPixel(x, y + 1);
        Color c11 = texture.GetPixel(x + 1, y + 1);

        Color32 result = Color32.Lerp(Color32.Lerp(c00, c10, u), Color32.Lerp(c01, c11, u), v);
        return result;
    }
}
