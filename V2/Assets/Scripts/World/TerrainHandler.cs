using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class TerrainHandler : MonoBehaviour
{
    public static TerrainHandler Instance;

    [Header("Continentalness")]
    public AnimationCurve continentalness_curve;
    public float continentalness_amplitude = 1f;
    public float continentalness_frequency = 0.0001f;
    public float domain_warp_amp = 100f; // TEMP
    public float domain_warp_freq = 0.1f; // Temp
    private List<NoiseMap> continentalness_maps;

    [Header("Erosion")]
    public AnimationCurve erosion_curve;
    public float erosion_amplitude = 1f;
    public float erosion_frequency = 0.0001f;
    private NoiseMap erosion_map;

    [Header("Foliage")]
    public AnimationCurve foliage_height_curve;
    public AnimationCurve foliage_curve;
    public float foliage_frequency;
    public float foliage_amplitude = 1f;
    public NoiseMap foliage_map;

    void Awake() {
        initialiseScript();
        loadNoiseMaps();
    }

    private void Update() {
        //this.continentalness_map.setFrequency( continentalness_frequency );
        foreach(NoiseMap map in continentalness_maps) {
            map.setFrequency(continentalness_frequency);
            map.noise.SetDomainWarpAmp(domain_warp_amp);
            map.noise.SetDomainWarpFrequency(domain_warp_freq);
        }

        this.erosion_map.setFrequency(erosion_frequency);
        this.foliage_map.setFrequency(foliage_frequency);
    }
    private void initialiseScript() {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }
    private void loadNoiseMaps() {
        this.continentalness_maps = new List<NoiseMap>();

        NoiseMap continentalness_map_1 = new NoiseMap(FastNoiseLite.NoiseType.OpenSimplex2, 1, continentalness_frequency);
        continentalness_map_1.noise.SetSeed(1);
        continentalness_map_1.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        continentalness_map_1.noise.SetFractalOctaves(10);
        continentalness_map_1.noise.SetFractalGain(.5f);
        continentalness_map_1.noise.SetFractalLacunarity(1.2f);
        continentalness_map_1.noise.SetFractalWeightedStrength(-1.5f);
        continentalness_map_1.noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        continentalness_map_1.noise.SetDomainWarpFrequency(domain_warp_freq);
        continentalness_map_1.noise.SetDomainWarpAmp(domain_warp_amp);

        NoiseMap continentalness_map_2 = new NoiseMap(FastNoiseLite.NoiseType.OpenSimplex2, 0.01f, continentalness_frequency * 10f);
        continentalness_map_2.noise.SetSeed(1);
        continentalness_map_2.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        continentalness_map_2.noise.SetFractalOctaves(10);
        continentalness_map_2.noise.SetFractalGain(.5f);
        continentalness_map_2.noise.SetFractalLacunarity(1.2f);
        continentalness_map_2.noise.SetFractalWeightedStrength(-1.5f);
        continentalness_map_2.noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        continentalness_map_2.noise.SetDomainWarpFrequency(domain_warp_freq * 10f);
        continentalness_map_2.noise.SetDomainWarpAmp(100);

        /*
        NoiseMap continentalness_map_2 = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, continentalness_frequency);
        continentalness_map_2.noise.SetSeed(Random.RandomRange(0, 999999999));
        continentalness_map_2.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        continentalness_map_2.noise.SetFractalOctaves(5);
        continentalness_map_2.noise.SetFractalGain(.5f);
        continentalness_map_2.noise.SetFractalLacunarity(2f);
        continentalness_map_2.noise.SetFractalWeightedStrength(0);
        */

        this.continentalness_maps.Add(continentalness_map_1);
        this.continentalness_maps.Add(continentalness_map_2);


        this.erosion_map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, erosion_frequency);
        this.erosion_map.noise.SetSeed(Random.RandomRange(0, 99999999));
        this.erosion_map.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        this.erosion_map.noise.SetFractalOctaves(5);
        this.erosion_map.noise.SetFractalGain(.7f);
        this.erosion_map.noise.SetFractalLacunarity(2f);
        this.erosion_map.noise.SetFractalWeightedStrength(.9f);

        this.foliage_map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, foliage_frequency);
        this.foliage_map.setAbsolute(true);
        this.foliage_map.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        this.foliage_map.noise.SetFractalOctaves(5);
        this.foliage_map.noise.SetFractalGain(.5f);
        this.foliage_map.noise.SetFractalLacunarity(2f);
        this.foliage_map.noise.SetFractalWeightedStrength(.1f);

        /*
        this.ledges_map = this.continentalness_map;
        this.ledges_map.noise.SetFractalType(FastNoiseLite.FractalType.PingPong);
        this.ledges_map.noise.SetFractalOctaves(3);
        this.ledges_map.noise.SetFractalLacunarity(10);
        this.ledges_map.noise.SetFractalWeightedStrength(0);
        this.ledges_map.noise.SetFractalPingPongStrength(10);
        */
    }
    public float getNoiseAtPosition(float x, float z) {
        float continentalness = GetContinentalnessAtPoint(x, z);
        float erosion = 1f;// GetErosionAtPoint(x, z);

        float val = continentalness * continentalness_amplitude * (erosion);

        return val;
    }

    public float GetContinentalnessAtPoint(float x, float z) {
        float continental_noise_val = 0;
        
        foreach(NoiseMap map in continentalness_maps) {
            continental_noise_val += map.getNoiseAtPosition(x, z);
        };

        //continental_noise_val /= continentalness_maps.Count;

        float continental_curve_val = continentalness_curve.Evaluate(continental_noise_val);

        return continental_curve_val;
    }
    public float GetErosionAtPoint(float x, float z) {
        float erosion_noise_val = erosion_map.getNoiseAtPosition(x, z);
        float erosion_curve_val = erosion_curve.Evaluate(erosion_noise_val);

        return erosion_curve_val;
    }
    public float GetFoliageDensityAtPoint(float x, float z) {
        float continentalness = GetContinentalnessAtPoint(x, z);
        float erosion = GetErosionAtPoint(x, z);

        float foliage_height_curve_val = foliage_height_curve.Evaluate(continentalness * erosion);
        float foliage_noise_val = foliage_map.getNoiseAtPosition(x, z);
        float foliage_curve_val = foliage_curve.Evaluate(foliage_noise_val) * foliage_amplitude;

        return (foliage_height_curve_val - foliage_curve_val) * 100;
    }

    /*
      - 0% DEEP OCEAN
      - 35% OCEAN
      - 40-50% SAND BANK
      - 55% PLAINS
    75% MOUNTAIN
    95% SNOW

    */
}
