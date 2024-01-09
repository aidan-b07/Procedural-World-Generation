using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class test : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        BiomeManager manager = new BiomeManager();

        Texture2D texture = new Texture2D(1000, 1000);
        Color[] colors = new Color[1000000];

        Texture2D texture2 = new Texture2D(1000, 1000);
        Color[] colors2 = new Color[1000000];

        for (int i = 0; i < 1000; i++) {
            for(int j = 0; j < 1000; j++) {
                float a = (manager.biome_blend_noise.GetNoise(i * 100, j * 100));

                if(a > -0.4f) {
                    a = Mathf.Abs(a) * 2.5f - 0.1f;
                    a = Mathf.Lerp(0, 1f, a);
                    //a = 0;//a = Mathf.SmoothStep(0f, 1f, Mathf.Abs(a * 3f));
                } else {
                    a = 1f;
                }

                float b =(manager.biome_noise.GetNoise(i * 100, j * 100) + 1);


                colors[i * 1000 + j] = Color.Lerp(Color.black, Color.white, a);
                colors2[i * 1000 + j] = Color.Lerp(Color.black, Color.white, b * .5f);
            }
        }

        texture.SetPixels(colors);
        texture.Apply();

        texture2.SetPixels(colors2);
        texture2.Apply();

        byte[] bytes = texture.EncodeToPNG();
        File.WriteAllBytes("Assets/blend.png", bytes);

        byte[] bytes2 = texture2.EncodeToPNG();
        File.WriteAllBytes("Assets/biome.png", bytes2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
