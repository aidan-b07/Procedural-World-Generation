using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plains_Biome : Biome {

    string name = "plains";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 1f;

    public override float AdaptVertex(float y_pos) {
        y_pos = 0.35f + y_pos / 5;
        y_pos *= amplitude_multiplier;

        return y_pos;
    }
}

