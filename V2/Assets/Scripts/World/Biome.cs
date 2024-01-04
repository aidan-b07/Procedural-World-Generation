using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Biome
{
    public abstract string getName();
    public abstract void loadNoise();
    public abstract float calculateNoiseAtPoint(float x, float z);
    public abstract Dictionary<string, Color> calculateTextureAtPoint(float world_y_pos, int pixel_x, int pixel_y);
    public abstract Color getIdColour();
    public abstract TextureContainer getTextureContainer();
}
