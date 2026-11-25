using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WavesManager : MonoBehaviour
{
    public GameObject wave_prefab;
    public static float vertex_length = 200f;

    // Start is called before the first frame update
    void Start()
    {
        GameObject obj = GameObject.Instantiate(wave_prefab);
        obj.GetComponent<WaveScript>().Init();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
