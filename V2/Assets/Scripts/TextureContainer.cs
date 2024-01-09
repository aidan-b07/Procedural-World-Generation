using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class TextureContainer : MonoBehaviour
{
    public Material material;
    public List<string> map_names;
    public Dictionary<string, Color32[]> map_values;

    public TextureContainer(Material material) {
        this.material = material;

        loadMaterialData();
    }
    public TextureContainer(string path_to_material) {
        this.material = Resources.Load("Materials/stone_material") as Material;

        loadMaterialData();
    }

    // Load the maps into a dict
    private void loadMaterialData() {
        Dictionary<string, Color32[]> pixels = new Dictionary<string, Color32[]>();

        foreach (string texture_name in TextureReference.Instance.map_names) {
            Texture2D texture = Instantiate(material.GetTexture(texture_name) as Texture2D);
            texture = resizeTexure(texture, TextureReference.Instance.pixels_per_length);
            pixels.Add(texture_name, texture.GetPixels32());
        }

        map_values = pixels;
    }

    // Get the pixels from each map in a material
    public Dictionary<string, Color32> getTextureAtPoint(int pixel_x, int pixel_y) {
        Dictionary<string, Color32> pixels = new Dictionary<string, Color32>();
        
        foreach(string name in TextureReference.Instance.map_names) {
            pixels[name] = map_values[name][pixel_y + pixel_x * TextureReference.Instance.pixels_per_length];
        }

        return pixels;
    }
    private Texture2D resizeTexure(Texture2D texture, int length) {
        Texture2D newTexture = new Texture2D(length, length);
        Color32[] colors = new Color32[length * length];
        
        for (int y = 0; y < length; y++) {
            for (int x = 0; x < length; x++) {
                colors[y + x * length] = TextureReference.Instance.GetPixelBilinear(texture, (float) x / length, (float) y / length);
            }
        }

        newTexture.SetPixels32(colors);
        newTexture.Apply();

        return newTexture;
    }
}
