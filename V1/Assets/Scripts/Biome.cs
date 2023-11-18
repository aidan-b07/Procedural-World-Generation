using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Biome
{
    public string name;
    public float frequency_multiplier;
    public float amplitude_multiplier;

    public abstract float AdaptVertex(float y_pos);
}
