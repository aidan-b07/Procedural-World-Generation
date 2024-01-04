using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MountainsBiome : Biome
{
    private List<NoiseMap> noise;

    private NoiseMap texture_noise;

    public MountainsBiome() {
        loadNoise();
        loadTextureNoise();
    }
    public override string getName() {
        return "mountains";
    }
    public override void loadNoise() {
        noise = new List<NoiseMap>();

        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 5000f, 0.0005f);
        one.setAbsolute(true);
        
        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 75f, 0.005f);
        two.noise.SetFractalType(FastNoiseLite.FractalType.Ridged);
        two.noise.SetFractalGain(-0.6f);
        two.noise.SetFractalLacunarity(1.5f);
        two.noise.SetFractalWeightedStrength(1f);
        two.noise.SetFractalOctaves(3);

        NoiseMap three = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 37.5f, 0.01f);
        three.noise.SetFractalType(FastNoiseLite.FractalType.Ridged);
        three.noise.SetFractalGain(-0.6f);
        three.noise.SetFractalLacunarity(1.5f);
        three.noise.SetFractalWeightedStrength(1f);
        three.noise.SetFractalOctaves(3);

        noise.Add(one);
        noise.Add(two);
    }
    public void loadTextureNoise() {
        this.texture_noise = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1f, 0.01f);
    }

    public override float calculateNoiseAtPoint(float x, float z) {

        float val = 0;

        foreach(NoiseMap map in noise) {
            val += map.getNoiseAtPosition(x, z);
        }

        // Multiply by biome blend strength
        val *= WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(x, z);

        return val;
    }


    public override Dictionary<string, Color> calculateTextureAtPoint(float world_y_pos, int pixel_x, int pixel_y) {
        return getTextureContainer().getTextureAtPoint(pixel_x, pixel_y);
    }
    public override Color getIdColour() {
        return Color.gray;
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.stone_container;
    }
}
