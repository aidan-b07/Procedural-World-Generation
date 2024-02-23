using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class test_BiomeManager : MonoBehaviour
{
    public List<Biome> biomes;
    public NoiseMap biome_noise;
    public NoiseMap biome_blend_noise;
    public int blend_search_amount = 50;
    public int blend_search_step = 10;

    public test_BiomeManager() {
        this.blend_search_step = 10;// WorldGenerator.Instance.chunk_step_size;
        loadNoise();
        loadBiomes();
        //loadTexture();
    }

    private void loadNoise() {
        biome_noise = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 1f, 0.0001f);
        //biome_noise.SetSeed(10);
        //biome_noise.noise.SetSeed(WorldGenerator.Instance.seed);
        biome_noise.noise.SetFrequency(0.0001f);
        biome_noise.noise.SetNoiseType(FastNoiseLite.NoiseType.Cellular);
        biome_noise.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);
        biome_noise.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        biome_noise.noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        biome_noise.noise.SetDomainWarpAmp(50);
        biome_noise.noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpProgressive);
        biome_noise.noise.SetFractalOctaves(10);
        biome_noise.setAbsolute(true);


        biome_blend_noise = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 1f, 0.0001f);
        //biome_blend_noise.SetSeed(WorldGenerator.Instance.seed);
        //biome_blend_noise.SetSeed(10);
        biome_blend_noise.noise.SetFrequency(0.0001f);
        biome_blend_noise.noise.SetNoiseType(FastNoiseLite.NoiseType.Cellular);
        biome_blend_noise.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        biome_blend_noise.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Div);
        biome_blend_noise.noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        biome_blend_noise.noise.SetDomainWarpAmp(50);
        biome_blend_noise.noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpProgressive);
        biome_blend_noise.noise.SetFractalOctaves(10);
        biome_blend_noise.setAbsolute(true);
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
    public int getBiomeIndexFromNoise(float noise) {
        float interval = 1f / biomes.Count;

        int count = 0;
        while (count < biomes.Count) {
            if (noise < interval * (count + 1)) {
                return count;
            }
            count++;
        }


        Debug.LogError("Biome couldn't be calculated");

        // Default return if the loop doesn't exit properly
        return 0;
    }
    public float getBlendStrengthAtPointV1(float x, float z) {
        float val = biome_blend_noise.getNoiseAtPosition(x, z);

        if (val >= -0.8f) {
            float val2 = Mathf.SmoothStep(0f, 1f, Mathf.Abs(val) * 1.25f);
            return val2;
        } else {
            return 1f;
        }
    }

    public float getBlendStrengthAtPointV2(float x, float z) {
        Dictionary<float, int> noise_vals = new Dictionary<float, int>();
        Biome centre_biome = getBiomeAtPoint(x, z);

        float x0 = biome_noise.getNoiseAtPosition(x - blend_search_amount * blend_search_step, z);
        float x1 = biome_noise.getNoiseAtPosition(x + blend_search_amount * blend_search_step, z);
        float z0 = biome_noise.getNoiseAtPosition(x, z - blend_search_amount * blend_search_step);
        float z1 = biome_noise.getNoiseAtPosition(x, z + blend_search_amount * blend_search_step);

        if (x0 == x1 && x1 == z0 && z0 == z1) {
            return 1f;
        }

        addOrIncrement(noise_vals, x0);
        addOrIncrement(noise_vals, x1);
        addOrIncrement(noise_vals, z0);
        addOrIncrement(noise_vals, z1);

        float c = biome_noise.getNoiseAtPosition(x, z);
        addOrIncrement(noise_vals, c);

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

        Dictionary<Biome, int> biome_vals = new Dictionary<Biome, int>();
        foreach (float f in noise_vals.Keys) {
            Biome biome = getBiomeFromNoise(f);

            if (biome_vals.ContainsKey(biome)) {
                biome_vals[biome] += noise_vals[f];
            } else {
                biome_vals[biome] = noise_vals[f];
            }
        }

        float v = biome_vals[centre_biome] / (float)(4 * (blend_search_amount - 1) + 1);
        //if (biome_vals.ContainsKey(WorldGenerator.Instance.biome_manager.getBiomeFromName("mountains"))) Debug.Log(v);

        return v;

        // Merge duplicates

        // Calculate biome ratio
        // Lerp between em all
    }

    public float getBlendStrengthAtPointV3(float x, float z) {
        int max = 100;
        int radius = 15 * 30;

        float initial = biome_noise.getNoiseAtPosition(x, z);

        for(int i = 0; i < max; i++) {
            float angle = Mathf.PI * 2 / (float) max;

            float x1 = x + Mathf.Cos(angle) * radius;
            float z1 = z + Mathf.Sin(angle) * radius;

            if(biome_noise.getNoiseAtPosition(x1, z1) != initial) {
                return biome_blend_noise.getNoiseAtPosition(x, z);
            }
        }

        Debug.Log("AYYY");
        return 1f;
    }
    public float getBlendStrengthAtPointV4(float x, float z) {
        float val = biome_blend_noise.getNoiseAtPosition(x, z);

        if (val >= -0.8f) {
            int max = 100;
            int radius = 15 * 30;
            float initial = biome_noise.getNoiseAtPosition(x, z);

            int a = 0;
            int b = 0;

            float c = getBiomeIndexFromNoise(biome_noise.getNoiseAtPosition(x, z));

            for (int i = 1; i <= blend_search_amount - 1; i++) {
                float e = getBiomeIndexFromNoise(biome_noise.getNoiseAtPosition(x + i * blend_search_step, z));
                float f = getBiomeIndexFromNoise(biome_noise.getNoiseAtPosition(x - i * blend_search_step, z));

                if (e != c) a++; else b++;
                if (f != c) a++; else b++;
            }
            for (int j = 1; j <= blend_search_amount - 1; j++) {
                float e = getBiomeIndexFromNoise(biome_noise.getNoiseAtPosition(x, z + j * blend_search_step));
                float f = getBiomeIndexFromNoise(biome_noise.getNoiseAtPosition(x, z - j * blend_search_step));

                if (e != c) a++; else b++;
                if (f != c) a++; else b++;
            }

            if (a < b * 0.1) {
                return 1;
            } else {
float val2 = Mathf.SmoothStep(0f, 1f, Mathf.Abs(val) * 1.25f);
            return val2;
            }

            
        } else {
            return 1f;
        }

        Debug.Log("AYYY");
        return 1f;
    }
    
    public float getBlendStrengthAtPointV5(float x, float z) {
        // Get vector positions of centre points
        // Get closest two within range of sample point
        // Lerp between the two
        return 0;
    }
    
    private void addOrIncrement(Dictionary<float, int> dict, float val) {
        if (dict.ContainsKey(val)) {
            dict[val]++;
        } else {
            dict[val] = 1;
        }
    }

    public void loadTexture() {
        int size = WorldProperties.Instance.map_size * WorldProperties.Instance.chunk_vertex_count / 2;

        Texture2D texture = new Texture2D(size, size);

        for (int i = 0; i < size; i++) {
            for (int j = 0; j < size; j++) {
                float x = i * 2 * WorldProperties.Instance.chunk_step_size;
                float z = j * 2 * WorldProperties.Instance.chunk_step_size;

                Biome biome = getBiomeAtPoint(x, z);

                texture.SetPixel(i, j, biome.getIdColour());
            }
        }

        byte[] bytes = texture.EncodeToPNG();
        string filePath = Path.Combine(Application.dataPath, "world_map.png");
        File.WriteAllBytes(filePath, bytes);
    }
    public Biome getBiomeFromName(string name) {
        foreach (Biome biome in biomes) {
            if (biome.getName().Equals(name)) {
                return biome;
            }
        }
        return null;
    }
}
