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
    public override Color32 getIdColour() {
        return Color.gray;
    }
    public override float getStructureRadius() {
        return 400;
    }
    public override GameObject getStructure(int hash, StructureSize size) {
        return structures[PseudoRandom.Instance.Generate((uint)hash, (uint)hash) % (structures.Length - 1)];
    }
}
