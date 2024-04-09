using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MountainsBiome : Biome
{
    private List<NoiseMap> noise;

    private NoiseMap snow_texture_noise;

    public MountainsBiome() {
        loadNoise();
        loadTextureNoise();
    }
    public override string getName() {
        return "mountains";
    }
    public override void loadNoise() {
        noise = new List<NoiseMap>();

        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 4000, 0.0005f);
        one.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        one.noise.SetFractalGain(0.75f);
        one.noise.SetFractalWeightedStrength(0.5f);
        one.noise.SetFractalOctaves(3);
        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 2000, 0.00075f);
        NoiseMap three = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1000, 0.002f);
        NoiseMap four = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 500, 0.004f);
        NoiseMap five = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 250, 0.008f);

        noise.Add(one);
        noise.Add(two);
        noise.Add(three);
        noise.Add(four);
        noise.Add(five);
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

        foreach(NoiseMap map in noise) {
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
