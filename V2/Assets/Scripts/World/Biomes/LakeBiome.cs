using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class LakeBiome : Biome
{
    private List<NoiseMap> noise;
    private Color32 sand_color_1 = new Color32(226, 192, 118, 255);

    private NoiseMap sand_grass_map;

    public LakeBiome() {
        loadNoise();
        loadTextureNoise();
    }
    public override string getName() {
        return "lake";
    }
    public override void loadNoise() {
        noise = new List<NoiseMap>();

        NoiseMap map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, -1000f, 0.0005f);
        map.setAbsolute(true);

        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 500f, 0.001f);

        noise.Add(map);
        noise.Add(two);
    }
    private void loadTextureNoise() {
        NoiseMap sandBoundary = new NoiseMap(FastNoiseLite.NoiseType.OpenSimplex2S, 1f, 0.01f);
        sandBoundary.setAbsolute(true);
        sandBoundary.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        sandBoundary.noise.SetFractalOctaves(5);
        sandBoundary.noise.SetFractalLacunarity(2f);
        sandBoundary.noise.SetFractalGain(0.6f);
        sandBoundary.noise.SetFractalWeightedStrength(0);

        this.sand_grass_map = sandBoundary;
    }
    public override float calculateNoiseAtPoint(float x, float z) {
        float val = 0;

        foreach (NoiseMap map in noise) {
            val += map.getNoiseAtPosition(x, z);
        }

        // Multiply by biome blend strength
        val = Mathf.Lerp(0, val, WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(x, z));

        return val;
    }
    public override Color32 getIdColour() {
        return Color.blue;
    }
    public override Dictionary<string, Color32> calculateTextureAtPoint(Vector3 world_pos, int pixel_x, int pixel_y, Vector3 normal) {
        // Normal grass
        if (world_pos.y > 8) return TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y);

        // Blend with strength
        float blend_strength = WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(world_pos.x, world_pos.z);
        if (blend_strength < 1f) {
            return TextureReference.Instance.lerpTexture(TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y),
                TextureReference.Instance.sand_desert_container.getTextureAtPoint(pixel_x, pixel_y),
                blend_strength);
        }

        // Grass - sand boundary
        if (world_pos.y > -192) {
            float val = Mathf.SmoothStep(0, 1f, (world_pos.y + 192) * 0.005f);

            return TextureReference.Instance.lerpTexture(TextureReference.Instance.sand_desert_container.getTextureAtPoint(pixel_x, pixel_y), TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y), val);
        }

        float angle = Vector3.Angle(Vector3.up, normal);
        if (angle > 150) return TextureReference.Instance.stone_container.getTextureAtPoint(pixel_x, pixel_y);
        else return TextureReference.Instance.sand_desert_container.getTextureAtPoint(pixel_x, pixel_y);
        

        return getTextureContainer().getTextureAtPoint(pixel_x, pixel_y);
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.sand_desert_container;
    }
    public override GameObject getStructure(int hash) {
        return null;
    }
    public override float getStructureRadius() {
        return 200;
    }
}
