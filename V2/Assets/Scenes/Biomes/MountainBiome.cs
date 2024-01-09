using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MountainBiome : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public MeshFilter meshFilter;

    int seed = 10;
    int step = 10;
    const int length = 100;

    [Header("Noise")]
    public float frequency_1 = 1.0f;
    public float amplitude_1 = 100f;
    public float frequency_2 = 1.0f;
    public float amplitude_2 = 200f;
    public float frequency_3 = 1.0f;
    public float amplitude_3 = 400f;
    public float frequency_4 = 1.0f;
    public float amplitude_4 = 800f;

    private List<NoiseMap> noiseList;

    // Start is called before the first frame update
    void Start()
    {
        loadNoise();
    }

    // Update is called once per frame
    void Update()
    {
        updateNoiseValues();

        Vector3[] vertices = getVertices();
        int[] triangles = calculateTriangles();

        meshFilter.mesh.Clear();

        meshFilter.mesh.vertices = vertices;
        meshFilter.mesh.triangles = triangles;
        meshFilter.mesh.RecalculateNormals();
    }

    private void loadNoise() {
        this.noiseList = new List<NoiseMap>();

        NoiseMap one = new NoiseMap(FastNoiseLite.NoiseType.Perlin, amplitude_1, frequency_1, seed);
        NoiseMap two = new NoiseMap(FastNoiseLite.NoiseType.Perlin, amplitude_2, frequency_2, seed);
        NoiseMap three = new NoiseMap(FastNoiseLite.NoiseType.Perlin, amplitude_3, frequency_3, seed);
        NoiseMap four = new NoiseMap(FastNoiseLite.NoiseType.Perlin, amplitude_4, frequency_4, seed);

        noiseList.Add(one); noiseList.Add(two);
        noiseList.Add(three); noiseList.Add(four);
    }
    private float GetNoise(float x, float z) {
        float val = 0;

        foreach(NoiseMap map in noiseList) {
            val += map.getNoiseAtPosition(x, z);
        }

        val /= noiseList.Count;

        return val;
    }

    private Vector3[] getVertices() {
        Vector3[] vertices = new Vector3[length * length];

        for(int i = 0; i < length; i++) {
            for(int j = 0; j < length; j++) {
                float x_pos = i * step;
                float z_pos = j * step;
                float y_pos = GetNoise(x_pos, z_pos);

                vertices[i * length + j] = new Vector3(x_pos, y_pos, z_pos);
            }
        }

        return vertices;
    }
    private int[] calculateTriangles() {
        int[] triangles = new int[(length - 1) * (length - 1) * 6];

        int count = 0;

        for (int i = 0; i <length - 1; i++) {
            for (int j = 0; j < length - 1; j++) {
                int baseIndex = j + i * length;

                /*  
                 *  1/3--------4
                 *   | \__     |
                 *   |    \__  |
                 *   |       \ |
                 *   0--------2/5
                 *  
                 */

                triangles[count] = baseIndex;
                triangles[count + 1] = baseIndex + 1;
                triangles[count + 2] = baseIndex + length;

                triangles[count + 3] = baseIndex + 1;
                triangles[count + 4] = baseIndex + 1 + length;
                triangles[count + 5] = baseIndex + length;

                count += 6;
            }
        }

        return triangles;
    }
    private void updateNoiseValues() {
        noiseList[0].setAmplitudeMultiplier(amplitude_1);
        noiseList[0].setFrequency(frequency_1);

        noiseList[1].setAmplitudeMultiplier(amplitude_2);
        noiseList[1].setFrequency(frequency_2);

        noiseList[2].setAmplitudeMultiplier(amplitude_3);
        noiseList[2].setFrequency(frequency_3);

        noiseList[3].setAmplitudeMultiplier(amplitude_4);
        noiseList[3].setFrequency(frequency_4);
    }
}
