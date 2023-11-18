using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Biome
{
    public string name;
    public float frequency_multiplier;
    public float amplitude_multiplier;
    
    public Biome(string name, float frequency_multiplier, float amplitude_multiplier) {
        this.name = name;
        this.frequency_multiplier = frequency_multiplier;
        this.amplitude_multiplier = amplitude_multiplier;
    }
}
