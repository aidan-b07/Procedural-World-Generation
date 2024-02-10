using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlainsBiome : Biome
{
    private GameObject[] structures;

    public PlainsBiome() {
        loadNoise();
        this.structures = loadStructures("Biomes/Plains/Structures");
    }
    public override string getName() {
        return "plains";
    }
    public override void loadNoise() {
    }
    public override float calculateNoiseAtPoint(float x, float z) {
        return 0f;
        return 1 * WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(x, z); ;
    }
    public override Color32 getIdColour() {
        return Color.green;
    }
    // TEMP
    public override Dictionary<string, Color32> calculateTextureAtPoint(Vector3 world_pos, int pixel_x, int pixel_y, Vector3 normal) {
        return new Dictionary<string, Color32>() { { "_BaseMap", new Color32(37, 255, 0, 255) } };
        return getTextureContainer().getTextureAtPoint(pixel_x, pixel_y);
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.grass_plains_container;
    }
    public override GameObject getStructure(int hash) {
        return structures[PseudoRandom.Instance.Generate((uint)hash, (uint)hash) % (structures.Length - 1)];
    }
    public override float getStructureRadius() {
        return 200;
    }
}
