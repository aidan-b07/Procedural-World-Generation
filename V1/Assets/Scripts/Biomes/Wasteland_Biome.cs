using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wasteland_Biome : Biome
{
    string name = "wastelands";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 12f;
    float offset = 1f;
    float strength;
    WorldGeneration worldGen_script;
    List<NoiseMap> noiseMaps;

    public Wasteland_Biome(WorldGeneration worldGen_script) {
        this.worldGen_script = worldGen_script;

        InitNoise();
    }
    public override float AdaptVertex(float y_pos, int x_pos, int z_pos) {
        this.strength = worldGen_script.biome_map.getStrengthAtPoint(x_pos, z_pos);

        y_pos = Mathf.Clamp(ApplyNoise(y_pos, x_pos, z_pos, strength), 0f, 0.9f) * amplitude_multiplier;

        /*
        if (strength <= 0.5f) {
            y_pos *= 2f * Mathf.Pow(strength, 2f);
        } else if (strength != 1f) {
            // Cartoony cliffs (smooth)
            //y_pos *= Mathf.Sin(strength * 2f) * 0.5f * Mathf.PI;
            // Drop cliffs (steep)
            y_pos *= -2f * Mathf.Pow((strength - 1f), 2f) + 1;
        }
        */

        y_pos = ((int) y_pos * 100f) * 0.01f;

        return y_pos;
    }
    public override float GetAmplitudeMultiplier() {
        return amplitude_multiplier;
    }
    public override Color getIdColour() {
        return Color.cyan;
    }
    public override void InitNoise() {
        this.noiseMaps = new List<NoiseMap>();
        this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.005f, 0, worldGen_script, true, true));
        //this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.01f, 1, worldGen_script, true, true));

        NoiseMap paths = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 0.0005f, 1, worldGen_script, false, true);
        FastNoiseLite noise = paths.noise;
        noise.SetSeed(UnityEngine.Random.Range(1, 100000000));
        noise.SetFrequency(0.008f);
        noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Euclidean);
        noise.SetCellularJitter(1f);
        noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        noise.SetDomainWarpAmp(30);
        noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpIndependent);
        noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Sub);
        paths.noise = noise;
        paths.generate_map();
        //this.noiseMaps.Add(paths);

        //this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.04f, 0, worldGen_script, true, true));
    }
    public override float ApplyNoise(float y_pos, int x_pos, int z_pos, float strength) {
        foreach (NoiseMap map in this.noiseMaps) {
            y_pos += map.get_height_at_point(new Vector2(x_pos, z_pos));
            continue;

            if (map.noise_type == FastNoiseLite.NoiseType.Cellular) {
                float val = map.get_height_at_point(new Vector2(x_pos, z_pos));
                if(val < 0.05f) {
                    y_pos *= 0.1f;
                }
            } else {
                y_pos += map.get_height_at_point(new Vector2(x_pos, z_pos));
            }
        }

        y_pos /= this.noiseMaps.Count;

        // Squared for fun
        // Clamped to reduce noise lines
        return y_pos * strength;// Mathf.Clamp(Mathf.Sqrt(strength), 0f, 0.8f);
    }
    public override Color getPixelAtPoint(int x, int y, float height) {
        return Color.green;
    }
    public override void generateStructureAtPoint(float x, float y, float z, Vector3 chunkOffset) {
    }
    public override void loadStructures() {
    }
}
