using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mountains_Biome : Biome
{
    string name = "mountains";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 3f;
    float offset = 2f;

    public override float AdaptVertex(float y_pos, int x_pos, int z_pos, WorldGeneration worldGen_script) {
        float strength = worldGen_script.biome_map.getStrengthAtPoint(x_pos, z_pos);
        y_pos = (y_pos + (y_pos * amplitude_multiplier) * strength) / 2;
        y_pos += offset * strength;

        return y_pos;
    }

    public override float GetAmplitudeMultiplier() {
        return amplitude_multiplier;
    }
    public override Color getIdColour() {
        return Color.gray;
    }
}
