using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PseudoRandom : MonoBehaviour
{
    public static PseudoRandom Instance;

    private uint state;
    private uint a = 1664525;
    private uint b = 1013904223;
    private uint c = 138759235;
    private uint m = (uint) Mathf.Pow(2, 31);

    public PseudoRandom() {
        initialiseScript();

        this.state = (uint) Random.Range(0, 999999999);
    }
    public PseudoRandom(uint state) {
        initialiseScript();

        this.state = state;
    }
    private void initialiseScript() {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    public int Generate(uint x, uint z) {
        this.state = (x * this.a + z * this.b + this.c) % this.m;
        uint hashed_result = this.HashFunction(this.state);
        return (int) hashed_result;
    }

    private uint HashFunction(uint value) {
        return (uint)value.GetHashCode() % this.m;
    }
}
