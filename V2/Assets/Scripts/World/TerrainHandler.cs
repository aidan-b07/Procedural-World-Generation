using System.Collections;
using System.Collections.Generic;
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

    [Header("Peaks-And_Vallys map")]
    public AnimationCurve pav_curve;
    public float pav_frequency = 0.00001f;
    public float pav_amplitude = 1f;
    private NoiseMap pav_map;

    [Header("[EXPERIMENTAL] Extreme Cliffs")]
    public AnimationCurve cliff_curve;
    public float cliff_amplitude = 1f;
    public float cliff_frequency = 0.00001f;
    private NoiseMap cliff_map;



    void Awake() {
        initialiseScript();
        loadNoiseMaps();
    }
    private void Update() {
        this.continentalness_map.setFrequency( continentalness_frequency );
        this.erosion_map.setFrequency(erosion_frequency);
        this.cliff_map.setFrequency(cliff_frequency);
        this.pav_map.setFrequency(cliff_frequency);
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

        this.cliff_map = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 1, cliff_frequency);
        this.cliff_map.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);
        this.cliff_map.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Hybrid);
        this.cliff_map.noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        this.cliff_map.noise.SetDomainWarpAmp(80);

        this.pav_map = new NoiseMap(FastNoiseLite.NoiseType.Perlin, 1, pav_frequency);
        this.pav_map.noise.SetFractalType(FastNoiseLite.FractalType.PingPong);
        this.pav_map.noise.SetFractalOctaves(4);
        this.pav_map.noise.SetFractalGain(.7f);
        this.pav_map.noise.SetFractalLacunarity(2.5f);
        this.pav_map.noise.SetFractalWeightedStrength(.3f);
        this.pav_map.noise.SetFractalPingPongStrength(2f);
        this.pav_map.noise.SetDomainWarpType(FastNoiseLite.DomainWarpType.OpenSimplex2);
        this.pav_map.noise.SetDomainWarpAmp(300f);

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
        float continental_noise_val = continentalness_map.getNoiseAtPosition(x, z);
        float continental_curve_val = continentalness_curve.Evaluate(continental_noise_val);

        float erosion_noise_val = erosion_map.getNoiseAtPosition(x, z);
        float erosion_curve_val = erosion_curve.Evaluate(erosion_noise_val);

        float cliff_noise_val = cliff_map.getNoiseAtPosition(x, z);
        float cliff_curve_val = cliff_curve.Evaluate(cliff_noise_val);

        float pav_noise_val = pav_map.getNoiseAtPosition(x, z);
        float pav_curve_val = pav_curve.Evaluate(pav_noise_val);

        float val = continental_curve_val * continentalness_amplitude * (erosion_curve_val);
        val += cliff_curve_val * cliff_amplitude;
        val += pav_curve_val * pav_amplitude;

        return val;
    }
    
}
