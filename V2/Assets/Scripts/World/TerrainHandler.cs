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
    private NoiseMap continentalness_map;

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
        this.continentalness_map.setFrequency( continentalness_frequency );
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
        this.continentalness_map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, continentalness_frequency);
        this.continentalness_map.noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        this.continentalness_map.noise.SetFractalOctaves(5);
        this.continentalness_map.noise.SetFractalGain(.5f);
        this.continentalness_map.noise.SetFractalLacunarity(2f);
        this.continentalness_map.noise.SetFractalWeightedStrength(0);

        this.erosion_map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, erosion_frequency);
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
        float erosion = GetErosionAtPoint(x, z);

        float val = continentalness * continentalness_amplitude * (erosion);

        return val;
    }

    public float GetContinentalnessAtPoint(float x, float z) {
        float continental_noise_val = continentalness_map.getNoiseAtPosition(x, z);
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

}
