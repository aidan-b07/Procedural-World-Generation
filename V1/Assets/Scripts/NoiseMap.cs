using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NoiseMap : MonoBehaviour
{
    private float[,] map;
    public FastNoiseLite noise;
    public FastNoiseLite.NoiseType noise_type;
    private float amplitude;
    private bool absolute_value;
    private bool negative = false;

    private WorldGeneration worldGen_script;

    public NoiseMap(FastNoiseLite.NoiseType type, float frequency, int persistance, WorldGeneration worldGen_script, bool auto_generate, bool absolute_value) {
        this.amplitude = Mathf.Pow(0.5f, persistance);
        this.absolute_value = absolute_value;
        this.worldGen_script = worldGen_script;
        this.noise_type = type;

        this.noise = new FastNoiseLite();
        noise.SetNoiseType(type);
        noise.SetSeed(Random.Range(1, 100000000));
        noise.SetFrequency(frequency / worldGen_script.lod);

        if (auto_generate) generate_map();
        
    }
    public NoiseMap(FastNoiseLite.NoiseType type, float frequency, int persistance, WorldGeneration worldGen_script, bool auto_generate, bool absolute_value, bool negative) {
        this.amplitude = Mathf.Pow(0.5f, persistance);
        this.absolute_value = absolute_value;
        this.worldGen_script = worldGen_script;
        this.negative = negative;

        this.noise = new FastNoiseLite();
        noise.SetNoiseType(type);
        noise.SetSeed(Random.Range(1, 100000000));
        noise.SetFrequency(frequency);

        //if (auto_generate) generate_map();

    }

    public void generate_map() {

        int size = worldGen_script.map_size * WorldGeneration.chunk_size + 1;
        map = new float[size + 1, size + 1];

        if (absolute_value) {
            for (int x = 0; x < size; x++) {
                for (int y = 0; y < size; y++) {
                    float val = noise.GetNoise(x, y);

                    map[x, y] = (val + 1f) / 2f;
                }
            }
        } else {
            for (int x = 0; x < size; x++) {
                for (int y = 0; y < size; y++) {
                    float val = noise.GetNoise(x, y);

                    map[x, y] = val;
                }
            }
        }
    }
    
    public float get_height_at_point(Vector2 point) {
        if (negative) return - clamp01(noise.GetNoise(point.x, point.y));
        return clamp01(noise.GetNoise(point.x, point.y));

        if(negative) return map[(int)(point.x), (int)(point.y)]
             * -this.amplitude;

        return map[(int) (point.x), (int) (point.y)]
             * this.amplitude;
    }

    public void setDomainWarp(FastNoiseLite.DomainWarpType domain_type, float amplitude) {
        noise.SetDomainWarpType(domain_type);
        noise.SetDomainWarpAmp(amplitude);
    }

    private float clamp01(float input) {
        return (input + 1) / 2f;
    }
}
