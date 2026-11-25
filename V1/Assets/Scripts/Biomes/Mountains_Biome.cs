using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mountains_Biome : Biome
{
    private WorldGeneration worldGen_script;

    string name = "mountains";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 10f;
    float offset = 0f;
    float strength;
    List<NoiseMap> noiseMaps;

    public Mountains_Biome (WorldGeneration worldGen_script) {
        this.worldGen_script = worldGen_script;

        InitNoise();
    }
    public override float AdaptVertex(float y_pos, int x_pos, int z_pos) {
        this.strength = worldGen_script.biome_map.getStrengthAtPoint(x_pos, z_pos);

        // Apply biome mods
        y_pos = ApplyNoise(y_pos, x_pos, z_pos, strength) * amplitude_multiplier;

        /*
        if (strength != 1f) {
            Debug.Log(strength);
            y_pos *= strength * 2f - 1f; }
        */
        if (strength <= 0.5f) {
            y_pos *= 2f * Mathf.Pow(strength, 2f);
        } else if (strength != 1f) {
            // Cartoony cliffs (smooth)
            //y_pos *= Mathf.Sin(strength * 2f) * 0.5f * Mathf.PI;
            // Drop cliffs (steep)
            y_pos *= -2f * Mathf.Pow((strength - 1f), 2f) + 1;
        }
        return y_pos;
    }

    public override float GetAmplitudeMultiplier() {
        return amplitude_multiplier;
    }
    public override Color getIdColour() {
        return Color.gray;
    }

    public override void InitNoise() {
        this.noiseMaps = new List<NoiseMap>();
        this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.002f, 0, worldGen_script, true, true));
        this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.008f, 2, worldGen_script, true, false));
        //this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.008f, 2, worldGen_script, true, true));
    }
    public override float ApplyNoise(float y_pos, int x_pos, int z_pos, float strength) {
        foreach (NoiseMap map in this.noiseMaps) {
            y_pos += map.get_height_at_point(new Vector2(x_pos, z_pos));
        }

        y_pos /= this.noiseMaps.Count;

        // Squared for fun
        // Clamped to reduce noise lines
        return y_pos * strength;// Mathf.Clamp(Mathf.Sqrt(strength), 0f, 0.8f);
    }
    public override Color getPixelAtPoint(int x, int y, float height) {
        // Goes from 0 - amplitude

        // We want color to lerp fade over 10% of distance between 45%-55%

        // 0-0.1 = yellow
        //      lerp green 
        // 0.1-1 = green
        // 1-10 = gray

        if (height < 0.09f) {
            return Color.yellow;
        } else if(height < 0.11f) {
            return Color.Lerp(Color.yellow, Color.green, (height - 0.09f) / 0.02f);
        } else if (height < 0.1f) {
            return Color.green;
        } else {
            return Color.gray;
        }
        return Color.green;
    }

    public override void generateStructureAtPoint(float x, float y, float z, Vector3 chunkOffset) {
    }
    public override void loadStructures() {
    }
}
