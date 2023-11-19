using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class BiomeMap : MonoBehaviour
{
    private float[,] biome_map;
    private float[,] strength_map;
    private FastNoiseLite biome_noise;
    private FastNoiseLite strength_noise;
    private FastNoiseLite.NoiseType type = FastNoiseLite.NoiseType.Cellular;
    private int noise_size;
    private float frequency = 0.001f;
    private float amplitude = 1f;

    private WorldGeneration worldGen_script;

    public BiomeMap(WorldGeneration worldGen_script) {
        this.worldGen_script = worldGen_script;
        generate_map();
    }

    public void generate_map() {
        this.biome_noise = new FastNoiseLite();
        biome_noise.SetNoiseType(type);
        biome_noise.SetSeed(UnityEngine.Random.Range(1, 100000000));
        biome_noise.SetFrequency(this.frequency);

        biome_noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        biome_noise.SetCellularJitter(1f);
        biome_noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        biome_noise.SetDomainWarpAmp(100f);
        biome_noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpIndependent);
        biome_noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);


        noise_size = worldGen_script.map_size * worldGen_script.chunk_size + 1;

        biome_map = new float[noise_size + 1, noise_size + 1];
        strength_map = new float[noise_size + 1, noise_size + 1];

        for (int x = 0; x < noise_size; x++) {
            for (int y = 0; y < noise_size; y++) {
                float val = biome_noise.GetNoise(x, y);

                biome_map[x, y] = val;
                //Biome biome = getBiomeAtPoint(x, y);
                //biome_map.Add(new float[,] { { x, y } }, new Dictionary<Biome, float>() { { biome, 1f } });
            }
        }

        //blend(this.noise);
        blendv2(this.biome_noise);
        //generateTexture();
    }

    private void blendv2(FastNoiseLite noise) {
        FastNoiseLite edge_map = noise;
        noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Sub);

        for (int x = 0; x < noise_size; x++) {
            for (int y = 0; y < noise_size; y++) {
                float val = noise.GetNoise(x, y);

                strength_map[x, y] = val;
            }
        }
    }
    public Biome getBiomeAtPoint(int x, int z) {
        float val = this.biome_map[x, z];

        int count = 0;
        while (true) {
            if(val < (2f * (1f + count) / worldGen_script.biomes.Count) - 1f) {
                return worldGen_script.biomes.ElementAt(count);
            }
            count++;
        }

        if(val < -.66f) {
            return worldGen_script.biomes.ElementAt(0);
        } else if (val >= -0.66f && val < 0.33f) {
            return worldGen_script.biomes.ElementAt(1);
        } else {
            return worldGen_script.biomes.ElementAt(2);
        }
    }
    public Biome getBiomeAtPoint(Vector2 point) {
        return getBiomeAtPoint((int) point.x, (int) point.y);
    }
    public float getStrengthAtPoint(int x, int z) {
        float val = this.strength_map[x, z];
        val = (val + 1);
        return val;
    }

    public void setDomainWarp(FastNoiseLite.DomainWarpType domain_type, float amplitude) {
        biome_noise.SetDomainWarpType(domain_type);
        biome_noise.SetDomainWarpAmp(amplitude);
    }

    public void generateTexture() {
        Texture2D texture = new Texture2D(noise_size + 1, noise_size + 1);

        for(int x = 0; x < noise_size; x++) {
            for(int z = 0; z < noise_size; z++) {
                texture.SetPixel(x, z, getBiomeAtPoint(x, z).getIdColour());
            }
        }
        texture.Apply();

        Debug.Log("TEXTURE APPLIED");

        System.IO.File.WriteAllBytes(Application.dataPath + "/Image.png", texture.EncodeToPNG());

        //worldGen_script.gameObject.GetComponent<MeshRenderer>().material.mainTexture = (texture);
    }
}
