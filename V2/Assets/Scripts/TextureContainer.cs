using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureContainer : MonoBehaviour
{
    public Material material;
    public List<string> map_names;
    public Dictionary<string, Color[]> map_values;

    public TextureContainer(Material material) {
        this.material = material;

        loadMapNames();
        loadMaterialData();
    }
    public TextureContainer(string path_to_material) {
        this.material = Resources.Load("Materials/stone_material") as Material;

        loadMapNames();
        loadMaterialData();
    }

    // Gets the names of all valid maps in the material
    private void loadMapNames() {
        List<string> maps = new List<string>();

        foreach (string texture_name in material.GetTexturePropertyNames()) {
            if (material.GetTexture(texture_name) != null) {
                maps.Add(texture_name);
            }
        }

        this.map_names = maps;
    }

    // Load the maps into a dict
    private void loadMaterialData() {
        Dictionary<string, Color[]> pixels = new Dictionary<string, Color[]>();

        foreach (string texture_name in map_names) {
            Texture2D texture = Instantiate(material.GetTexture(texture_name) as Texture2D);
            texture = resizeTexure(texture, TextureReference.Instance.pixels_per_length);

            pixels.Add(texture_name, texture.GetPixels());
        }

        map_values = pixels;
    }

    // Get the pixels from each map in a material
    public Dictionary<string, Color> getTextureAtPoint(int pixel_x, int pixel_y) {
        Dictionary<string, Color> pixels = new Dictionary<string, Color>();
        
        foreach(string name in map_values.Keys) {
            pixels[name] = map_values[name][pixel_y + pixel_x * TextureReference.Instance.pixels_per_length];
        }

        return pixels;
    }
    private Texture2D resizeTexure(Texture2D texture, int length) {
        Texture2D newTexture = new Texture2D(length, length);
        Color[] colors = new Color[length * length];
        
        for (int y = 0; y < length; y++) {
            for (int x = 0; x < length; x++) {
                colors[y + x * length] = texture.GetPixelBilinear((float) x / length, (float) y / length);
            }
        }

        newTexture.SetPixels(colors);
        newTexture.Apply();

        return newTexture;
    }
}
