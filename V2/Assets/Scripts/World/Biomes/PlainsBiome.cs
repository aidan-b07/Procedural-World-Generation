using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlainsBiome : Biome
{
    private GameObject[] large_structures;
    private GameObject[] medium_structures;
    private GameObject[] small_structures;

    public PlainsBiome() {
        loadNoise();
        this.large_structures = loadStructures("Biomes/Plains/Structures/Large");
        this.medium_structures = loadStructures("Biomes/Plains/Structures/Medium");
        this.small_structures = loadStructures("Biomes/Plains/Structures/Small");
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
    public override GameObject getStructure(int hash, StructureSize size) {
        switch (size) {
            case StructureSize.LARGE:
                return large_structures[PseudoRandom.Instance.Generate((uint)hash, (uint)hash) % (large_structures.Length - 1)];
            case StructureSize.MEDIUM:
                return medium_structures[PseudoRandom.Instance.Generate((uint)hash, (uint)hash) % (medium_structures.Length - 1)];
            case StructureSize.SMALL:
            default:
                return small_structures[PseudoRandom.Instance.Generate((uint)hash, (uint)hash) % (small_structures.Length - 1)];
        }
        
    }
    public override float getStructureRadius() {
        return 500;
    }
}
