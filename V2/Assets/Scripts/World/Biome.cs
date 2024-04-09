using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Biome
{
    public abstract string getName();
    public abstract void loadNoise();
    public abstract float calculateNoiseAtPoint(float x, float z);
    public abstract Color32 getIdColour();
    public abstract GameObject getStructure(int hash, StructureSize size);
    public GameObject[] loadStructures(string path) {
        Object[] s = Resources.LoadAll(path, typeof(GameObject));

        GameObject[] structures = new GameObject[s.Length];

        int count = 0;
        foreach (Object o in s) {
            GameObject prefab = o as GameObject;

            if (prefab != null) {
                structures[count] = prefab;
            }
            count++;
        }

        return structures;
    }
    public abstract float getStructureRadius();
}
