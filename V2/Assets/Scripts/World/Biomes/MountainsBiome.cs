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
        val = Mathf.Lerp(0, val, WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(x, z));
        
        return val;
    }
    public override Dictionary<string, Color32> calculateTextureAtPoint(Vector3 world_pos, int pixel_x, int pixel_y, Vector3 normal) {

        //return new Dictionary<string, Color> { { "_MainTex", Color.Lerp(Color.red, Color.blue, Vector3.Angle(Vector3.up, normal) / 360f) } };

        // if facing up
        float angle = Vector3.Angle(Vector3.up, normal);


        // For snow
        // TODO: Integrate strength such that its dependent on height and strenght
        if (angle < 100f) {
            if (world_pos.y > 1800) {
                return TextureReference.Instance.snow_container.getTextureAtPoint(pixel_x, pixel_y);
            }

            if (world_pos.y > 1300) {
                float val = Mathf.SmoothStep(0, 1f, snow_texture_noise.getNoiseAtPosition((int)world_pos.x, (int)world_pos.z)) * Mathf.SmoothStep(0, 1f, (world_pos.y - 1300) * 0.002f);

                if (val > 0.5) {
                    return TextureReference.Instance.snow_container.getTextureAtPoint(pixel_x, pixel_y);
                }
            }


        }
        // For grass

        if (angle < 40f) {
            return TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y);
        } else if(angle < 60) {
            return TextureReference.Instance.lerpTexture(TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y), TextureReference.Instance.stone_container.getTextureAtPoint(pixel_x, pixel_y), (angle - 50) * 0.05f);
        }


        return getTextureContainer().getTextureAtPoint(pixel_x, pixel_y);
    }
    public override Color32 getIdColour() {
        return Color.gray;
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.stone_container;
    }
    public override GameObject getStructure(int hash) {
        return null;
    }
    public override float getStructureRadius() {
        return 200;
    }
}
