using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JungleBiome : Biome
{
    private List<NoiseMap> noise;
    private GameObject[] structures;

    private NoiseMap grass_texture_noise;

    public JungleBiome() {
        loadNoise();
        loadTextureNoise();
        this.structures = loadStructures("Biomes/Jungle/Structures");
    }
    public override string getName() {
        return "mountains";
    }
    public override void loadNoise() {

    }
    public void loadTextureNoise() {
        NoiseMap grass = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1f, 0.0005f);
        grass.setAbsolute(true);
        grass.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        grass.noise.SetFractalOctaves(5);
        grass.noise.SetFractalLacunarity(2f);
        grass.noise.SetFractalGain(0.6f);
        grass.noise.SetFractalWeightedStrength(0);

        this.grass_texture_noise = grass;
    }

    public override float calculateNoiseAtPoint(float x, float z) {
        return 0;
    }
    public override Dictionary<string, Color32> calculateTextureAtPoint(Vector3 world_pos, int pixel_x, int pixel_y, Vector3 normal) {

        //return new Dictionary<string, Color> { { "_MainTex", Color.Lerp(Color.red, Color.blue, Vector3.Angle(Vector3.up, normal) / 360f) } };

        // if facing up
        //float angle = Vector3.Angle(Vector3.up, normal);

        // For snow
        // TODO: Integrate strength such that its dependent on height and strenght
        float val = grass_texture_noise.getNoiseAtPosition(
            (int) world_pos.x * TextureReference.pixels_per_vertex + pixel_x % TextureReference.pixels_per_vertex, 
            (int) world_pos.z * TextureReference.pixels_per_vertex + pixel_y % TextureReference.pixels_per_vertex);

        Dictionary<string, Color32> blend_texture;

        if (val < 0.2f) {
            blend_texture = TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y);
        } else if (val <= 0.6f) {
            blend_texture = TextureReference.Instance.lerpTexture(TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y),
                TextureReference.Instance.dirt_container.getTextureAtPoint(pixel_x, pixel_y),
                (val - 0.2f) * 2.5f);
        } else {
            blend_texture = TextureReference.Instance.dirt_container.getTextureAtPoint(pixel_x, pixel_y);
        }

        // Blend with strength
        float blend_strength = WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(world_pos.x, world_pos.z);
        if (blend_strength < 1f) {

            return TextureReference.Instance.lerpTexture(TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y),
                blend_texture,
                blend_strength);
        } else {
            return blend_texture;
        }
    }
    public override Color32 getIdColour() {
        return Color.gray;
    }
    public override float getStructureRadius() {
        return 400;
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.dirt_container;
    }
    public override GameObject getStructure(int hash) {
        return structures[PseudoRandom.Instance.Generate((uint)hash, (uint)hash) % (structures.Length - 1)];
    }
}
