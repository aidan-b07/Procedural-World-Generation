using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoiseMap : MonoBehaviour
{
    public FastNoiseLite noise;
    public float amplitude_multiplier;              // Should be 0-1
    public bool absolute = false;

    public NoiseMap(FastNoiseLite.NoiseType noiseType, float amplitude_multiplier, float frequency) {
        noise = new FastNoiseLite(WorldGenerator.Instance.seed);
        noise.SetNoiseType(noiseType);
        noise.SetFrequency(frequency);
        noise.SetSeed(WorldGenerator.Instance.seed);

        this.amplitude_multiplier = amplitude_multiplier;
    }

    public float getNoiseAtPosition(float x, float z) {
        if(absolute) return (noise.GetNoise(x, z) + 1) * 0.5f * amplitude_multiplier;

        return noise.GetNoise(x, z) * amplitude_multiplier;
    }

    public void setAbsolute(bool absolute) {
        this.absolute = absolute;
    }
}
