using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class test : MonoBehaviour
{
    private test_BiomeManager manager;

    // Start is called before the first frame update
    void Start()
    {
        manager = new test_BiomeManager();
        //save_tex(0);
        //save_tex(1);
        //save_tex(2);
        save_tex(3);
    }

    private void save_tex(int v) {
        Texture2D texture = new Texture2D(1000, 1000);
        Color[] colors = new Color[1000000];

        Texture2D texture2 = new Texture2D(1000, 1000);
        Color[] colors2 = new Color[1000000];

        float low = 0.5f;
        float high = 0.5f;

        for (int i = 0; i < 1000; i++) {
            for (int j = 0; j < 1000; j++) {

                float a;

                switch(v) {
                    case 0:
                        a = (manager.getBlendStrengthAtPointV1(i * 100, j * 100));
                        break;
                    case 1:
                        a = (manager.getBlendStrengthAtPointV2(i * 100, j * 100));
                        break;
                    case 2:
                        a = (manager.getBlendStrengthAtPointV3(i * 100, j * 100));
                        break;
                    case 3:
                        a = (manager.getBlendStrengthAtPointV4(i * 100, j * 100));
                        break;
                    default: 
                        a = 0;
                        break;
                }

                if (a < low) low = a;
                else if (a > high) high = a;

                /*
                if(a > -0.4f) {
                    a = Mathf.Abs(a) * 2.5f - 0.1f;
                    a = Mathf.Lerp(0, 1f, a);
                    //a = 0;//a = Mathf.SmoothStep(0f, 1f, Mathf.Abs(a * 3f));
                } else {
                    a = 1f;
                }
                */

                float b = (manager.biome_noise.getNoiseAtPosition(i * 100, j * 100) + 1);


                colors[i * 1000 + j] = Color.Lerp(Color.black, Color.white, a);
                colors2[i * 1000 + j] = Color.Lerp(Color.black, Color.white, b * .5f);
            }
        }

        texture.SetPixels(colors);
        texture.Apply();

        texture2.SetPixels(colors2);
        texture2.Apply();

        byte[] bytes = texture.EncodeToPNG();
        File.WriteAllBytes("Assets/blend-" + v + ".png", bytes);

        byte[] bytes2 = texture2.EncodeToPNG();
        File.WriteAllBytes("Assets/biome.png", bytes2);

        Debug.Log(low + " " + high);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
