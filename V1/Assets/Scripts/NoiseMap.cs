using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NoiseMap : MonoBehaviour
{
    private float[,] map;
    private FastNoiseLite noise;
    private FastNoiseLite.NoiseType type;
    private float frequency;
    private float amplitude;
    private float step;

    private WorldGeneration worldGen_script;

    public NoiseMap(FastNoiseLite.NoiseType type, float frequency, int persistance, WorldGeneration worldGen_script, bool auto_generate) {
        this.frequency = frequency;
        this.amplitude = Mathf.Pow(0.5f, persistance);
        this.step = 1 / (worldGen_script.map_size * worldGen_script.chunk_size);
        this.type = type;

        this.worldGen_script = worldGen_script;

        this.noise = new FastNoiseLite();

        if (auto_generate) generate_map();
    }

    public void generate_map() {
        noise.SetNoiseType(type);
        noise.SetSeed(Random.Range(1, 100000000));
        noise.SetFrequency(this.frequency);
        
        if(type == FastNoiseLite.NoiseType.Cellular) {
            noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
            noise.SetCellularJitter(1f);
            noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
            noise.SetDomainWarpAmp(100f);
            noise.SetFractalType(FastNoiseLite.FractalType.DomainWarpIndependent);
            noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);
        }

        int size = worldGen_script.map_size * worldGen_script.chunk_size + 1;
        map = new float[size + 1, size + 1];

        float t1 = Time.fixedDeltaTime;
        for (int x = 0; x < size; x++) {
            for (int y = 0; y < size; y++) {
                float val = noise.GetNoise(x, y) * 5;

                if (float.IsNaN(val)) print("NaN: " + x + " : " + y);

                map[x, y] = val;
            }
        }
        float t2 = Time.fixedDeltaTime;

        Debug.Log("Noise Generated in: " + ((float) (t2 - t1) / 1000) + "ms");
    }
    
    public float get_height_at_point(Vector2 point) {
        return map[(int) (point.x), (int) (point.y)]
             * this.amplitude;
    }

    public void setDomainWarp(FastNoiseLite.DomainWarpType domain_type, float amplitude) {
        noise.SetDomainWarpType(domain_type);
        noise.SetDomainWarpAmp(amplitude);
    }
}
