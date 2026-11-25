using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

public class Plains_Biome : Biome {

    string name = "plains";
    float frequency_multiplier = 1f;
    float amplitude_multiplier = 1f;
    float offset = 0f;
    float strength;
    WorldGeneration worldGen_script;
    List<NoiseMap> noiseMaps;

    NoiseMap tree_map;
    List<GameObject> trees;

    private Color beach_sand = new Color(248 / 255f, 243 / 255f, 222 / 255f);

    public Plains_Biome(WorldGeneration worldGen_script) {
        this.worldGen_script = worldGen_script;

        InitNoise();
        loadStructures();
    }
    public override float AdaptVertex(float y_pos, int x_pos, int z_pos) {
        this.strength = worldGen_script.biome_map.getStrengthAtPoint(x_pos, z_pos);

        // Apply biome mods
        y_pos = ApplyNoise(y_pos, x_pos, z_pos, strength);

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
        noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.01f, 0, worldGen_script, true, true));
        //noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.01f, 1, worldGen_script, true));
        //noiseMaps.Add(new NoiseMap(FastNoiseLite.NoiseType.Value, 0.02f, 2, worldGen_script, true));

        tree_map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 0.02f, 0, worldGen_script, true, true);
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
        if(height < 0f) {
            return Color.black;
        } else if(height < 0.1f) {
            return beach_sand;
        } else {
            return Color.green;
        }
        return Color.green;
    }
    public override void generateStructureAtPoint(float x, float y, float z, Vector3 chunkOffset) {
        //if ((int) x % 1000000 != 0) return;
        //if ((int) z % 1000000 != 0) return;
        try {
            Vector3 tree_offset = new Vector3(Random.RandomRange(-64f, 64f), 0, Random.RandomRange(-64f, 64f));
            Vector2 position = new Vector2(x + tree_offset.x + chunkOffset.x, z + tree_offset.z + chunkOffset.z);
            
            float strength = worldGen_script.biome_map.getStrengthAtPoint((int)position.x, (int)position.y);
            if (strength != 1) return;

            float val = tree_map.get_height_at_point(position);
            if (val <= Random.Range(0f, 1f)) {
                int tree = Random.Range(0, trees.Count);
                GameObject.Instantiate(trees.ElementAt(tree),TerrainChunk.raycast_downwards(position.x, position.y), trees.ElementAt(tree).transform.rotation);
            }
        } catch (IndexOutOfRangeException e) { };
    }
    public override void loadStructures() {
        this.trees = new List<GameObject>();

        this.trees.Add(Resources.Load("Structures/Trees/Tree1") as GameObject);
        this.trees.Add(Resources.Load("Structures/Trees/Tree2") as GameObject);
        this.trees.Add(Resources.Load("Structures/Trees/Tree3") as GameObject);
        this.trees.Add(Resources.Load("Structures/Trees/Tree4") as GameObject);
        this.trees.Add(Resources.Load("Structures/Trees/Tree5") as GameObject);
    }
}

