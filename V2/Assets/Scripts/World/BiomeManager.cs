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
    public FastNoiseLite biome_noise;
    public FastNoiseLite biome_blend_noise;

    public BiomeManager() {
        loadNoise();
        loadBiomes();
        //loadTexture();
    }

    private void loadNoise() {
        biome_noise = new FastNoiseLite();
        //biome_noise.SetSeed(10);
        biome_noise.SetSeed(WorldGenerator.Instance.seed);
        biome_noise.SetFrequency(0.0001f);
        biome_noise.SetNoiseType(FastNoiseLite.NoiseType.Cellular);
        biome_noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);
        biome_noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        biome_noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        biome_noise.SetDomainWarpAmp(50);
        biome_noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpProgressive);
        biome_noise.SetFractalOctaves(10);
       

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
            new MountainsBiome(),
            new DesertBiome(),
            new LakeBiome(),
            new ExtremeMountainsBiome(),
            new JungleBiome(),
        };
    }
    public Biome getBiomeAtPoint(float x, float z) {
        // Convert range to 0-1f
        float val = (biome_noise.GetNoise(x, z) + 1f) * 0.5f;

        float interval = 1f / biomes.Count;

        int count = 0;
        while (count < biomes.Count) {
            if (val < interval * (count + 1)) {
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
