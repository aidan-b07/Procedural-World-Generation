using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class Desert_Biome : Biome
{
    string name = "desert";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 4f;
    float offset = 0f;
    float strength;
    WorldGeneration worldGen_script;
    List<NoiseMap> noiseMaps;

    NoiseMap tree_map;
    List<GameObject> trees;

    private NoiseMap sand_texture_map;
    private Color sand_color_1;
    private Color sand_color_2;

    public Desert_Biome(WorldGeneration worldGen_script) {
        this.worldGen_script = worldGen_script;

        InitNoise();
        loadStructures();

        sand_texture_map = new NoiseMap(FastNoiseLite.NoiseType.Value, .6f, 0, worldGen_script, true, true);
        sand_color_1 = new Color(226 / 255f, 192 / 255f, 118 / 255f);
        sand_color_2 = new Color(172 / 255f, 137 / 255f, 46 / 255f);
    }
    public override float AdaptVertex(float y_pos, int x_pos, int z_pos) {
        this.strength = worldGen_script.biome_map.getStrengthAtPoint(x_pos, z_pos);

        // Apply biome mods
        y_pos = ApplyNoise(y_pos, x_pos, z_pos, strength) * amplitude_multiplier;

        y_pos += offset * strength;

        /*
        if (strength != 1f) {
            Debug.Log(strength);
            y_pos *= strength * 2f - 1f; }
        */

        if (strength <= 0.5f) {
            y_pos *= 2 * Mathf.Pow(strength, 2);
        } else {
            y_pos *= -2 * Mathf.Pow((strength - 1), 2) + 1;
        }
        return y_pos;
    }
    public override float GetAmplitudeMultiplier() {
        return amplitude_multiplier;
    }
    public override Color getIdColour() {
        return Color.green;
    }
    public override void InitNoise() {
        this.noiseMaps = new List<NoiseMap>();

        this.noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.002f, 1, worldGen_script, true, true));


        NoiseMap dunes = new NoiseMap(FastNoiseLite.NoiseType.OpenSimplex2, 0.0013f, 0, worldGen_script, false, true);
        dunes.noise.SetFractalType(FastNoiseLite.FractalType.Ridged);
        dunes.noise.SetFractalOctaves(1);
        dunes.noise.SetFractalLacunarity(1.5f);
        dunes.noise.SetFractalGain(0.7f);
        dunes.noise.SetFractalWeightedStrength(0f);
        dunes.generate_map();
        noiseMaps.Add(dunes);

        NoiseMap noise = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 0.002f, 0, worldGen_script, false, true);
        noise.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Euclidean);
        noise.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Div);
        noise.generate_map();
        //noiseMaps.Add(noise);

        NoiseMap noise2 = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 0.002f, 1, worldGen_script, false, true);
        noise2.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Euclidean);
        noise2.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Div);
        noise2.generate_map();
        //noiseMaps.Add(noise2);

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
        float val = sand_texture_map.get_height_at_point(new Vector2(x, y));

        
        return Color.Lerp(this.sand_color_1, this.sand_color_2, val);
    }
    public override void generateStructureAtPoint(float x, float y, float z, Vector3 chunkOffset) {
        //if ((int) x % 1000000 != 0) return;

    }
    public override void loadStructures() {

    }
}
