using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using Application = UnityEngine.Device.Application;

public class TerrainHandler : MonoBehaviour
{
    public static TerrainHandler Instance;

    [Header("Continentalness")]
    public AnimationCurve continentalness_curve;
    
    /*
        A constant that will be multiplied with the noise
        Defines how much of an overall effect the map will have on the terrain
    */
    public float continentalness_amplitude = 1f;
    
    /*
     * The frequency of the map
     * Lower frequencies result in a larger area being effected by one "node"
     */
    public float continentalness_frequency = 0.0001f;
    
    /*
     * The amplitude of the domain warp
     * Essentially defines how "bumpy" the terrain will be
     */
    public float domain_warp_amp = 100f; // TEMP
    
    /*
     * Defines the frequency of the bumps
     * Higher frequencies will result in tighter packed bumps
     */
    public float domain_warp_freq = 0.1f; // Temp
    public int fractal_octaves = 3;
    public float fractal_gain = 2f;
    public float fractal_lacunarity = 1.2f;
    public float fractal_strength = -1.5f;
    private NoiseMapParallel continentalness_map;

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
        continentalness_map.setFrequency(continentalness_frequency);
        continentalness_map.noise.SetDomainWarpAmp(domain_warp_amp);
        continentalness_map.noise.SetDomainWarpFrequency(domain_warp_freq);
        continentalness_map.noise.SetFractalOctaves(fractal_octaves);
        continentalness_map.noise.SetFractalGain(fractal_gain);
        continentalness_map.noise.SetFractalLacunarity(fractal_lacunarity);
        continentalness_map.noise.SetFractalWeightedStrength(fractal_strength);
        continentalness_map.noise.SetPostAmplitude(continentalness_amplitude);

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
        this.continentalness_map = new NoiseMapParallel(FastNoiseLiteParallel.NoiseType.OpenSimplex2, 1, continentalness_frequency);
        this.continentalness_map.noise.SetSeed(Random.RandomRange(0, 999999999));
        this.continentalness_map.noise.SetFractalType(FastNoiseLiteParallel.FractalType.FBm);
        this.continentalness_map.noise.SetFractalOctaves(3);
        this.continentalness_map.noise.SetFractalGain(2f);
        this.continentalness_map.noise.SetFractalLacunarity(1.2f);
        this.continentalness_map.noise.SetFractalWeightedStrength(-1.5f);
        this.continentalness_map.noise.SetDomainWarpType(FastNoiseLiteParallel.DomainWarpType.OpenSimplex2);
        this.continentalness_map.noise.SetDomainWarpAmp(100);
        this.continentalness_map.noise.SetPostAmplitude(continentalness_amplitude);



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

    public Vector3[] GetChunkVertices(Vector3 chunk_offset) {
        Vector3[] vertices = this.continentalness_map.noise.GenerateChunkPoints(chunk_offset);

        for(int i = 0; i < vertices.Length; i++) {
            vertices[i].y = continentalness_curve.Evaluate(vertices[i].y) * continentalness_amplitude;
        }

        return vertices;
    }

    public void LoadImageMap()
    {
        int length = WorldProperties.Instance.chunk_vertex_length * WorldProperties.Instance.map_size;
        Texture2D texture = new Texture2D(length, length);

        for (int i = 0; i < WorldProperties.Instance.map_size; i++)
        {
            for (int j = 0; j <= WorldProperties.Instance.map_size; j++)
            {
                Vector3 offset = new Vector3(i * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST, 0,
                    j * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST);
                Vector3[] points = GetChunkVertices(offset);

                for (int k = 0; k < points.Length; k++)
                {
                    texture.SetPixel(i * WorldProperties.Instance.chunk_vertex_length + k / WorldProperties.Instance.chunk_vertex_length,
                        j * WorldProperties.Instance.chunk_vertex_length + k % WorldProperties.Instance.chunk_vertex_length,
                        Color.Lerp(Color.black, Color.white, points[k].y));
                }
            }
        }
        
        texture.Apply();
        byte[] bytes = texture.EncodeToPNG();
        var dirPath = Path.Combine(Application.dataPath, "image.png");
        File.WriteAllBytes(dirPath, bytes);
    }

    public float GetContinentalnessAtPoint(float x, float z) {
        float continental_noise_val = 0;// this.continentalness_map.getNoiseAtPosition(x, z);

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
