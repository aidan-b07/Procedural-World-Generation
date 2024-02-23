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
        return 1 * WorldProperties.Instance.biome_manager.getBlendStrengthAtPoint(x, z); ;
    }
    public override Color32 getIdColour() {
        return Color.green;
    }
    public override GameObject getStructure(int hash) {
        return structures[PseudoRandom.Instance.Generate((uint)hash, (uint)hash) % (structures.Length - 1)];
    }
    public override float getStructureRadius() {
        return 500;
    }
}
