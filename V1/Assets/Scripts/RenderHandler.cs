using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RenderHandler : MonoBehaviour {
    public WorldGeneration worldGen_script;
    public GameObject plane;

    public int render_distance = 2;
    private Vector3 previous_chunk = Vector3.zero;

    // Update is called once per frame
    void Update() {
        // Current position : chunk offset
        Vector3 currentChunk = new Vector3((int)transform.position.x / WorldGeneration.chunk_size, 0, (int)transform.position.z / WorldGeneration.chunk_size);
        if (currentChunk.Equals(previous_chunk)) return;

        plane.transform.position = currentChunk + new Vector3(0, 100, 0);

        previous_chunk = currentChunk;
        

        /*
        // Remove old chunks (out of range)
        foreach (GameObject chunk in worldGen_script.loadedChunks.ToList()) {
            Vector3 relativeOffset = chunk.transform.position / WorldGeneration.chunk_size;

            if (Mathf.Abs(relativeOffset.x - currentChunk.x) > render_distance && Mathf.Abs(relativeOffset.z - currentChunk.z) > render_distance) {
                worldGen_script.loadedChunks.Remove(chunk);
                Destroy(chunk);
            }
        }
        */

        // Add new chunks
        for (int x = -render_distance; x < render_distance; x++) {
            for (int z = -render_distance; z < render_distance; z++) {
                Vector3 offset = currentChunk + new Vector3(x * WorldGeneration.chunk_size, 0, z * WorldGeneration.chunk_size);

                if(worldGen_script.loadedChunks.Find(x => x.chunk_offset.Equals(offset)) == null) {
                    Debug.Log("B");
                    worldGen_script.loadChunk(offset);
                }
            }
        }
    }
}
