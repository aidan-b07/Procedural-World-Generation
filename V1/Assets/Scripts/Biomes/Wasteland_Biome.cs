using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wasteland_Biome : Biome
{
    string name = "wastelands";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 1f;
    float offset = 1f;

    public override float AdaptVertex(float y_pos, int x_pos, int z_pos, WorldGeneration worldGen_script) {
        float strength = worldGen_script.biome_map.getStrengthAtPoint(x_pos, z_pos);
        y_pos = (y_pos + (y_pos * amplitude_multiplier) * strength) / 2;
        y_pos += offset * strength;
        if (y_pos > 0) {
            if (y_pos <= 1.6f) { 
                y_pos = Mathf.Round(y_pos * 10f) * 0.1f; 
            } else {
                y_pos = 1.6f;
            }
        }

        return y_pos;
    }
    public override float GetAmplitudeMultiplier() {
        return amplitude_multiplier;
    }
    public override Color getIdColour() {
        return Color.cyan;
    }
}
