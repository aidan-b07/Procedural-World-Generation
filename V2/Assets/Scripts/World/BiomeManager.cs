using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class BiomeManager : MonoBehaviour
{
    public List<Biome> biomes;
    public NoiseMap biome_noise;
    public FastNoiseLite biome_blend_noise;
    public int blend_search_amount = 50;
    public int blend_search_step = 2;

    public BiomeManager() {
        this.blend_search_step = WorldGenerator.Instance.chunk_step_size;
        loadNoise();
        loadBiomes();
        //loadTexture();
    }

    private void loadNoise() {
        biome_noise = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 1f, 0.0001f);
        //biome_noise.SetSeed(10);
        biome_noise.noise.SetSeed(WorldGenerator.Instance.seed);
        biome_noise.noise.SetFrequency(0.0001f);
        biome_noise.noise.SetNoiseType(FastNoiseLite.NoiseType.Cellular);
        biome_noise.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);
        biome_noise.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        biome_noise.noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        biome_noise.noise.SetDomainWarpAmp(50);
        biome_noise.noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpProgressive);
        biome_noise.noise.SetFractalOctaves(10);
       

        biome_blend_noise = new FastNoiseLite();
        biome_blend_noise.SetSeed(WorldGenerator.Instance.seed);
        //biome_blend_noise.SetSeed(10);
        biome_blend_noise.SetFrequency(0.0001f);
        biome_blend_noise.SetNoiseType(FastNoiseLite.NoiseType.Cellular);
        biome_blend_noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        biome_blend_noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Div);
        biome_blend_noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        biome_blend_noise.SetDomainWarpAmp(50);
        biome_blend_noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpProgressive);
        biome_blend_noise.SetFractalOctaves(10);
    }
    private void loadBiomes() {
        biomes = new List<Biome> {
            new PlainsBiome(),
            //new MountainsBiome(),
            //new DesertBiome(),
            //new LakeBiome(),
            new ExtremeMountainsBiome(),
            new JungleBiome(),
        };
    }
    public Biome getBiomeAtPoint(float x, float z) {
        // Convert range to 0-1f
        float val = biome_noise.getNoiseAtPosition(x, z);

        return getBiomeFromNoise(val);
    }
    public Biome getBiomeFromNoise(float noise) {
        float interval = 1f / biomes.Count;

        int count = 0;
        while (count < biomes.Count) {
            if (noise < interval * (count + 1)) {
                return biomes.ElementAt(count);
            }
            count++;
        }


        Debug.LogError("Biome couldn't be calculated");

        // Default return if the loop doesn't exit properly
        return biomes.LastOrDefault(); // Return the last biome as a default
    }
    public float getBlendStrengthAtPoint(float x, float z) {
        float val = biome_blend_noise.GetNoise(x, z);

        if (val >= -0.8f) {
            float val2 = Mathf.SmoothStep(0f, 1f, Mathf.Abs(val) * 1.25f);
            return val2;
        } else {
            return 1f;
        }
    }

    public float getBlendStrengthAtPointV2(float x, float z) {
        TimeLogger.Instance.blendNoiseTimer.startTimer();

        Dictionary<float, int> noise_vals = new Dictionary<float, int>();
        Biome centre_biome = getBiomeAtPoint(x, z);

        float x0 = biome_noise.getNoiseAtPosition(x - blend_search_amount * blend_search_step, z);
        float x1 = biome_noise.getNoiseAtPosition(x + blend_search_amount * blend_search_step, z);
        float z0 = biome_noise.getNoiseAtPosition(x, z - blend_search_amount * blend_search_step);
        float z1 = biome_noise.getNoiseAtPosition(x, z + blend_search_amount * blend_search_step);

        if (x0 == x1 && x1 == z0 && z0 == z1) {
            TimeLogger.Instance.blendNoiseTimer.stopTimer();
            return 1f;
        }

        addOrIncrement(noise_vals, x0);
        addOrIncrement(noise_vals, x1);
        addOrIncrement(noise_vals, z0);
        addOrIncrement(noise_vals, z1);

        float c = biome_noise.getNoiseAtPosition(x, z);
        addOrIncrement(noise_vals, c);

        TimeLogger.Instance.blendNoiseTimer_iteration.startTimer();
        for (int i = 1; i <= blend_search_amount - 1; i++) {
            float val = biome_noise.getNoiseAtPosition(x + i * blend_search_step, z);
            float val2 = biome_noise.getNoiseAtPosition(x - i * blend_search_step, z);
            addOrIncrement(noise_vals, val);
            addOrIncrement(noise_vals, val2);
        }
        for (int j = 1; j <= blend_search_amount - 1; j++) {
            float val = biome_noise.getNoiseAtPosition(x, z + j * blend_search_step);
            float val2 = biome_noise.getNoiseAtPosition(x, z - j * blend_search_step);
            addOrIncrement(noise_vals, val);
            addOrIncrement(noise_vals, val2);
        }
        // Binary search
        TimeLogger.Instance.blendNoiseTimer_iteration.stopTimer();

        TimeLogger.Instance.blendNoiseTimer_biome.startTimer();
        Dictionary<Biome, int> biome_vals = new Dictionary<Biome, int>();
        foreach(float f in noise_vals.Keys) {
            Biome biome = getBiomeFromNoise(f);

            if (biome_vals.ContainsKey(biome)) {
                biome_vals[biome] += noise_vals[f];
            } else {
                biome_vals[biome] = noise_vals[f];
            }
        }
        TimeLogger.Instance.blendNoiseTimer_biome.stopTimer();

        float v = biome_vals[centre_biome] / (float) (4 * blend_search_amount);
        //if (biome_vals.ContainsKey(WorldGenerator.Instance.biome_manager.getBiomeFromName("mountains"))) Debug.Log(v);
        TimeLogger.Instance.blendNoiseTimer.stopTimer();
        return v;

        // Merge duplicates

        // Calculate biome ratio
        // Lerp between em all
    }
    private void addOrIncrement(Dictionary<float, int> dict, float val) {
        if (dict.ContainsKey(val)) {
            dict[val]++;
        } else {
            dict[val] = 1;
        }
    }

    public void loadTexture() {
        int size = WorldGenerator.Instance.map_size * WorldGenerator.Instance.chunk_vertex_count / 2;

        Texture2D texture = new Texture2D(size, size);

        for(int i = 0; i < size; i++) {
            for(int j = 0; j < size; j++) {
                float x = i * 2* WorldGenerator.Instance.chunk_step_size;
                float z = j * 2 * WorldGenerator.Instance.chunk_step_size;

                Biome biome = getBiomeAtPoint(x, z);

                texture.SetPixel(i, j, biome.getIdColour());
            }
        }

        byte[] bytes = texture.EncodeToPNG();
        string filePath = Path.Combine(Application.dataPath, "world_map.png");
        File.WriteAllBytes(filePath, bytes);
    }
    public Biome getBiomeFromName(string name) {
        foreach(Biome biome in biomes) {
            if(biome.getName().Equals(name)) {
                return biome;
            }
        }
        return null;
    }
}
