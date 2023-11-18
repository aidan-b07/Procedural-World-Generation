using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ocean_Biome : Biome
{
    string name = "plains";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 0.5f;

    public override float AdaptVertex(float y_pos) {
        y_pos -= 1f; // Ensures above sea level
        y_pos *= amplitude_multiplier; // Flattens

        return y_pos;
    }
}
