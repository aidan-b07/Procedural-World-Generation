using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoiseMap {
    public FastNoiseLite noise;
    public float amplitude_multiplier;              // Should be 0-1
    public bool absolute = false;
    public FUNCTION_MANIPULATOR function_manipulator;

    public NoiseMap(FastNoiseLite.NoiseType noiseType, float amplitude_multiplier, float frequency) {
        noise = new FastNoiseLite(1);
        //noise = new FastNoiseLite(WorldGenerator.Instance.seed);
        noise.SetNoiseType(noiseType);
        noise.SetFrequency(frequency);
        //noise.SetSeed(WorldGenerator.Instance.seed);

        this.amplitude_multiplier = amplitude_multiplier;
    }
    public NoiseMap(FastNoiseLite.NoiseType noiseType, float amplitude_multiplier, float frequency, int seed) { // Remove
        noise = new FastNoiseLite(seed);
        noise.SetNoiseType(noiseType);
        noise.SetFrequency(frequency);
        noise.SetSeed(seed);

        this.amplitude_multiplier = amplitude_multiplier;
    }


    public float getNoiseAtPosition(float x, float z) {
        noise.DomainWarp(ref x, ref z);
        float value = noise.GetNoise(x, z);

        if (absolute) value = (value + 1) * 0.5f;

        switch (function_manipulator) {
            case FUNCTION_MANIPULATOR.SIN:
                value = Mathf.Sin(value); break;
            case FUNCTION_MANIPULATOR.SQUARE:
                if (value > 0) {
                    value = value * value; break;
                } else {
                    value = -(value * value); break;
                }
            case FUNCTION_MANIPULATOR.ABSOLAVERAGE:
                value = (value + 1) * 0.5f;
                break;
        }

        return value * amplitude_multiplier;
    }

    public void setAbsolute(bool absolute) {
        this.absolute = absolute;
    }
    public void setFunctionManipulator(FUNCTION_MANIPULATOR function) {
        this.function_manipulator = function;
    }
    public void setFrequency(float frequency) {
        noise.SetFrequency(frequency);
    }
    public void setAmplitudeMultiplier(float amplitude) {
        this.amplitude_multiplier = amplitude;
    }
}
public class NoiseMapParallel {
    public FastNoiseLiteParallel noise;
    public float amplitude_multiplier;              // Should be 0-1
    public bool absolute = false;
    public FUNCTION_MANIPULATOR function_manipulator;

    public NoiseMapParallel(FastNoiseLiteParallel.NoiseType noiseType, float amplitude_multiplier, float frequency) {
        noise = new FastNoiseLiteParallel(1);
        //noise = new FastNoiseLite(WorldGenerator.Instance.seed);
        noise.SetNoiseType(noiseType);
        noise.SetFrequency(frequency);
        //noise.SetSeed(WorldGenerator.Instance.seed);

        this.amplitude_multiplier = amplitude_multiplier;
    }
    public NoiseMapParallel(FastNoiseLiteParallel.NoiseType noiseType, float amplitude_multiplier, float frequency, int seed) { // Remove
        noise = new FastNoiseLiteParallel(seed);
        noise.SetNoiseType(noiseType);
        noise.SetFrequency(frequency);
        noise.SetSeed(seed);

        this.amplitude_multiplier = amplitude_multiplier;
    }

    public void setAbsolute(bool absolute) {
        this.absolute = absolute;
    }
    public void setFunctionManipulator(FUNCTION_MANIPULATOR function) {
        this.function_manipulator = function;
    }
    public void setFrequency(float frequency) {
        noise.SetFrequency(frequency);
    }
    public void setAmplitudeMultiplier(float amplitude) {
        this.amplitude_multiplier = amplitude;
    }
}

public class NoiseMapParallelDynamic {
    public LinkedList<FastNoiseLiteParallel> noise;
    public float amplitude_multiplier;
    public bool absolute = false;
    public FUNCTION_MANIPULATOR function_manipulator;

    public NoiseMapParallelDynamic(FastNoiseLiteParallel.NoiseType noiseType, float amplitude_multiplier, float frequency) {
        noise = new FastNoiseLiteParallel(1);
        //noise = new FastNoiseLite(WorldGenerator.Instance.seed);
        noise.SetNoiseType(noiseType);
        noise.SetFrequency(frequency);
        //noise.SetSeed(WorldGenerator.Instance.seed);

        this.amplitude_multiplier = amplitude_multiplier;
    }
    public NoiseMapParallel(FastNoiseLiteParallel.NoiseType noiseType, float amplitude_multiplier, float frequency, int seed) { // Remove
        noise = new FastNoiseLiteParallel(seed);
        noise.SetNoiseType(noiseType);
        noise.SetFrequency(frequency);
        noise.SetSeed(seed);

        this.amplitude_multiplier = amplitude_multiplier;
    }

    public void setAbsolute(bool absolute) {
        this.absolute = absolute;
    }
    public void setFunctionManipulator(FUNCTION_MANIPULATOR function) {
        this.function_manipulator = function;
    }
    public void setFrequency(float frequency) {
        noise.SetFrequency(frequency);
    }
    public void setAmplitudeMultiplier(float amplitude) {
        this.amplitude_multiplier = amplitude;
    }
}

public enum FUNCTION_MANIPULATOR {
    SIN, SQUARE, ABSOLAVERAGE
}