using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class LakeBiome : Biome
{
    private List<NoiseMap> noise;
    private Color sand_color_1 = new Color(226 / 255f, 192 / 255f, 118 / 255f);
    public LakeBiome() {
        loadNoise();
    }
    public override string getName() {
        return "lake";
    }
    public override void loadNoise() {
        noise = new List<NoiseMap>();

        NoiseMap map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, -1000f, 0.0005f);
        map.setAbsolute(true);
        noise.Add(map);
    }
    public override float calculateNoiseAtPoint(float x, float z) {
        float val = 0;

        foreach (NoiseMap map in noise) {
            val += map.getNoiseAtPosition(x, z);
        }

        // Multiply by biome blend strength
        val *= WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(x, z);

        return val;
    }
    public override Color getIdColour() {
        return Color.blue;
    }
    public override Dictionary<string, Color> calculateTextureAtPoint(float world_y_pos, int pixel_x, int pixel_y) {
        return getTextureContainer().getTextureAtPoint(pixel_x, pixel_y);
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.sand_desert_container;
    }
}
