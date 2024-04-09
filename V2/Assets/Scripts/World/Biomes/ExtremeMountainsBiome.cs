using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtremeMountainsBiome : Biome {
    private List<NoiseMap> noise;

    private NoiseMap snow_texture_noise;

    public ExtremeMountainsBiome() {
        loadNoise();
        loadTextureNoise();
    }
    public override string getName() {
        return "extreme_mountains";
    }
    public override void loadNoise() {
        noise = new List<NoiseMap>();

        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 5000, 0.0001f);
        one.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        one.noise.SetFractalGain(0.75f);
        one.noise.SetFractalWeightedStrength(0.5f);
        one.noise.SetFractalOctaves(3);
        one.setAbsolute(true);

        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 2500, 0.0005f);
        two.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        two.noise.SetFractalGain(0.75f);
        two.noise.SetFractalWeightedStrength(0.5f);
        two.noise.SetFractalOctaves(3);
        //two.setAbsolute(true);

        NoiseMap three = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1250, 0.001f);
        three.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        three.noise.SetFractalGain(0.75f);
        three.noise.SetFractalWeightedStrength(0.5f);
        three.noise.SetFractalOctaves(3);
        //two.setAbsolute(true);

        noise.Add(one);
        noise.Add(two);
        noise.Add(three);
    }
    public void loadTextureNoise() {
        NoiseMap snow = new NoiseMap(FastNoiseLite.NoiseType.OpenSimplex2S, 1f, 0.01f);
        snow.setAbsolute(true);
        snow.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        snow.noise.SetFractalOctaves(5);
        snow.noise.SetFractalLacunarity(2f);
        snow.noise.SetFractalGain(0.6f);
        snow.noise.SetFractalWeightedStrength(0);

        this.snow_texture_noise = snow;
    }

    public override float calculateNoiseAtPoint(float x, float z) {

        float val = 0;

        foreach (NoiseMap map in noise) {
            val += Mathf.Clamp(map.getNoiseAtPosition(x, z), -0.8f * map.amplitude_multiplier, 0.8f * map.amplitude_multiplier);
        }



        // Multiply by biome blend strength
        val = Mathf.Lerp(0, val, WorldProperties.Instance.biome_manager.getBlendStrengthAtPoint(x, z));

        return val;
    }
    public override Color32 getIdColour() {
        return Color.gray;
    }
    public override GameObject getStructure(int hash, StructureSize size) {
        return null;
    }
    public override float getStructureRadius() {
        return 200;
    }
}
