using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NoiseMap : MonoBehaviour
{
    private float[,] map;
    private FastNoiseLite noise;
    private float amplitude;

    private WorldGeneration worldGen_script;

    public NoiseMap(FastNoiseLite.NoiseType type, float frequency, int persistance, WorldGeneration worldGen_script, bool auto_generate) {
        this.amplitude = Mathf.Pow(0.5f, persistance);

        this.worldGen_script = worldGen_script;

        this.noise = new FastNoiseLite();
        noise.SetNoiseType(type);
        noise.SetSeed(Random.Range(1, 100000000));
        noise.SetFrequency(frequency);

        if (auto_generate) generate_map();
    }

    public void generate_map() {

        int size = worldGen_script.map_size * worldGen_script.chunk_size + 1;
        map = new float[size + 1, size + 1];

        for (int x = 0; x < size; x++) {
            for (int y = 0; y < size; y++) {
                float val = noise.GetNoise(x, y) * 5;

                map[x, y] = val;
            }
        }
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
