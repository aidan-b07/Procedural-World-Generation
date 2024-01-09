using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Biome
{
    public abstract string getName();
    public abstract void loadNoise();
    public abstract float calculateNoiseAtPoint(float x, float z);
    public abstract Dictionary<string, Color32> calculateTextureAtPoint(Vector3 world_pos, int pixel_x, int pixel_y, Vector3 normal);
    public abstract Color32 getIdColour();
    public abstract TextureContainer getTextureContainer();
}
