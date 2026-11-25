using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ocean_Biome : Biome
{
    string name = "plains";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = -0.3f;
    float offset = -1f;
    float strength;
    WorldGeneration worldGen_script;
    List<NoiseMap> noiseMaps;

    public Ocean_Biome(WorldGeneration worldGen_script) {
        this.worldGen_script = worldGen_script;

        InitNoise();
    }
    public override float AdaptVertex(float y_pos, int x_pos, int z_pos) {
        this.strength = worldGen_script.biome_map.getStrengthAtPoint(x_pos, z_pos);

        y_pos = ApplyNoise(y_pos, x_pos, z_pos, strength);

        y_pos = (y_pos + (y_pos * amplitude_multiplier) * strength) / 2;
        y_pos += offset * strength;

        return y_pos;
    }

    public override float GetAmplitudeMultiplier() {
        return amplitude_multiplier;
    }
    public override Color getIdColour() {
        return Color.blue;
    }
    public override void InitNoise() {
        this.noiseMaps = new List<NoiseMap>();
        this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.01f, 1, worldGen_script, true, false));
    }
    public override float ApplyNoise(float y_pos, int x_pos, int z_pos, float strength) {
        foreach (NoiseMap map in this.noiseMaps) {
            y_pos = y_pos * map.get_height_at_point(new Vector2(x_pos, z_pos)) * strength;
        }
        return y_pos;
    }
    public override Color getPixelAtPoint(int x, int y, float height) {
        return Color.green;
    }

    public override void generateStructureAtPoint(float x, float y, float z, Vector3 chunkOffset) {
    }
    public override void loadStructures() {
    }
}
