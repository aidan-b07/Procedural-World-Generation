using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesertBiome : Biome
{
    private List<NoiseMap> noise;
    private Color32 sand_color_1 = new Color32(226, 192, 118, 255);
    private GameObject[] structures;

    public DesertBiome() {
        loadNoise();
        this.structures = loadStructures("Biomes/Desert/Structures");
    }
    public override string getName() {
        return "desert";
    }
    public override void loadNoise() {
        this.noise = new List<NoiseMap>();

        NoiseMap dunes = new NoiseMap(FastNoiseLite.NoiseType.OpenSimplex2, 500f, 0.0003f);
        dunes.noise.SetFractalType(FastNoiseLite.FractalType.Ridged);
        dunes.noise.SetFractalOctaves(1);
        dunes.noise.SetFractalLacunarity(1.5f);
        dunes.noise.SetFractalGain(0.7f);
        dunes.noise.SetFractalWeightedStrength(0f);
        dunes.setAbsolute(true);
        this.noise.Add(dunes);

        NoiseMap texture = new NoiseMap(FastNoiseLite.NoiseType.OpenSimplex2, 5f, 0.0003f);
        texture.noise.SetFractalType(FastNoiseLite.FractalType.PingPong);
        texture.noise.SetFractalOctaves(1);
        texture.noise.SetFractalLacunarity(1.5f);
        texture.noise.SetFractalGain(0.7f);
        texture.noise.SetFractalWeightedStrength(0f);
        texture.noise.SetFractalPingPongStrength(100f);
        //this.noise.Add(texture);

        NoiseMap noise = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 250f, 0.002f);
        noise.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Euclidean);
        noise.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Div);
        //this.noise.Add(noise);

        NoiseMap noise2 = new NoiseMap(FastNoiseLite.NoiseType.Cellular, 0.002f, 100f);
        noise2.noise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Euclidean);
        noise2.noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance2Div);
        //noiseMaps.Add(noise2);
    }
    public override float calculateNoiseAtPoint(float x, float z) {

        float val = 0;

        foreach (NoiseMap map in noise) {
            val += map.getNoiseAtPosition(x, z);
        }

        // Multiply by biome blend strength
        val = Mathf.Lerp(0, val, WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(x, z));

        return val;
    }
    public override Color32 getIdColour() {
        return sand_color_1;
    }

    public override Dictionary<string, Color32> calculateTextureAtPoint(Vector3 world_pos, int pixel_x, int pixel_y, Vector3 normal) {
        // Blend with strength
        float blend_strength = WorldGenerator.Instance.biome_manager.getBlendStrengthAtPoint(world_pos.x, world_pos.z);
        if (blend_strength < 1f) {
            return TextureReference.Instance.lerpTexture(TextureReference.Instance.grass_plains_container.getTextureAtPoint(pixel_x, pixel_y),
                TextureReference.Instance.sand_desert_container.getTextureAtPoint(pixel_x, pixel_y),
                blend_strength);
        }

        return getTextureContainer().getTextureAtPoint(pixel_x, pixel_y);
    }
    public override TextureContainer getTextureContainer() {
        return TextureReference.Instance.sand_desert_container;
    }
    public override GameObject getStructure(int hash) {
        return structures[PseudoRandom.Instance.Generate((uint) hash, (uint) hash) % (structures.Length - 1)];
    }
    public override float getStructureRadius() {
        return 200;
    }
}
