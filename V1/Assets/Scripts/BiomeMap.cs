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
    private float frequency = 0.0005f;
    private float amplitude = 0f;

    private WorldGeneration worldGen_script;

    /////// GENERATION ///////

    public BiomeMap(WorldGeneration worldGen_script) {
        this.worldGen_script = worldGen_script;

        // Generates the value map (defines which biome is in which region)
        generate_biome_value_map();

        // Generates the strength map (defines the blend between biomes)
        generate_biome_strength_map();

        // Load biomes
        //worldGen_script.biomes.Add(new Plains_Biome(worldGen_script));
        //worldGen_script.biomes.Add(new Mountains_Biome(worldGen_script));
        worldGen_script.biomes.Add(new Desert_Biome(worldGen_script));
                //biomes.Add(new Ocean_Biome(this));
        //worldGen_script.biomes.Add(new Wasteland_Biome(worldGen_script));

        // Generates the world texture for biomes
        //generateTexture();
    }

    public void generate_biome_value_map() {
        // Generate noise
        this.biome_noise = new FastNoiseLite();
        biome_noise.SetNoiseType(type);
        biome_noise.SetSeed(UnityEngine.Random.Range(1, 100000000));
        biome_noise.SetFrequency(this.frequency / worldGen_script.lod);

        biome_noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        biome_noise.SetCellularJitter(1f);
        biome_noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        biome_noise.SetDomainWarpAmp(100f);
        biome_noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpIndependent);
        biome_noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);

        // Set map size of noise
        noise_size = worldGen_script.map_size * WorldGeneration.chunk_vertex_length;

        

        // PRIMITIVE - Setting values to map
        /*

           biome_map = new float[noise_size, noise_size];

        for (int x = 0; x < noise_size; x++) {
            for (int y = 0; y < noise_size; y++) {
                float val = biome_noise.GetNoise(x, y);

                biome_map[x, y] = val;
            }
        }
        */
    }
    private void generate_biome_strength_map() {
        FastNoiseLite edge_map = this.biome_noise;
        edge_map.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Sub);
        this.strength_noise = edge_map;

        // PRIMITIVE - Setting values to map
        /*
         
strength_map = new float[noise_size, noise_size];

        for (int x = 0; x < noise_size; x++) {
            for (int y = 0; y < noise_size; y++) {
                float val = edge_map.GetNoise(x, y);

                strength_map[x, y] = val;
            }
        }
        */
    }
    public void generateTexture() {
            Texture2D texture = new Texture2D(noise_size, noise_size);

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

    //////// REFERENCES /////////
    
    public Biome getBiomeAtPoint(float x, float z) {
        int x_pos = (int)(x * worldGen_script.lod);
        int z_pos = (int)(z * worldGen_script.lod);

        float val = biome_noise.GetNoise(x, z);//this.biome_map[x_pos, z_pos];

        int count = 0;
        while (true) {
            if(val < (2f * (1f + count) / worldGen_script.biomes.Count) - 1f) {
                return worldGen_script.biomes.ElementAt(count);
            }
            count++;
        }
    }
    public Biome getBiomeFromIndex(int x, int z) {
        float val = biome_noise.GetNoise(x, z);//this.biome_map[x, z];

        int count = 0;
        while (true) {
            if (val < (2f * (1f + count) / worldGen_script.biomes.Count) - 1f) {
                return worldGen_script.biomes.ElementAt(count);
            }
            count++;
        }
    }
    public Biome getBiomeAtPoint(Vector2 point) {
        return getBiomeAtPoint(point.x, point.y);
    }
    

    public float getStrengthAtPoint(float x, float z) {
        float val = strength_noise.GetNoise(x, z); //this.strength_map[(int)(x * worldGen_script.lod), (int)(z * worldGen_script.lod)];

        if (val > -0.5f) return 1f;

        return Mathf.Abs((val + 1) / 0.5f);



        val = (val + 1) / 2;
        return val;
    }
    public float[,] getStrengthMap() {
        return this.strength_map;
    }
}
