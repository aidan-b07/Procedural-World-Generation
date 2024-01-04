using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlainsBiome : Biome
{
    public PlainsBiome() {
        loadNoise();
    }
    public override string getName() {
        return "plains";
    }
    public override void loadNoise() {
    }
    public override float calculateNoiseAtPoint(float x, float z) {
        return 0;
    }
    public override Color getIdColour() {
        return Color.green;
    }
    // TEMP
    public override Dictionary<string, Color> calculateTextureAtPoint(float world_y_pos, int pixel_x, int pixel_y) {
        return getTextureContainer().getTextureAtPoint(pixel_x, pixel_y);
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.grass_plains_container;
    }
}
