using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Biome {
    public string name;
    public float frequency_multiplier;
    public float amplitude_multiplier;
    public abstract float AdaptVertex(float y_pos, int x_pos, int z_pos);

    public abstract float GetAmplitudeMultiplier();
    public abstract Color getIdColour();
    public abstract void InitNoise();
    public abstract float ApplyNoise(float y_pos, int x_pos, int z_pos, float strength);
    public abstract Color getPixelAtPoint(int x, int y, float height);
    public abstract void generateStructureAtPoint(float x, float y, float z, Vector3 chunkOffset);
    public abstract void loadStructures();
}
