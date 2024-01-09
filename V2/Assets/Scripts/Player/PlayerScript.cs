using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField]
    private WorldGenerator worldGenerator;

    // Location vars
    private int[] chunk_offset = new int[2];

    // Update is called once per frame
    void Update()
    {
        
    }

    private void updatePosition() {
        int[] _chunk_offset = WorldGenerator.Instance.getIndexFromOffset(transform.position);

        // The offset that the player is relative to the chunk
        int[] offset_offset = new int[2];

        // Update offset if it is changed
        if (chunk_offset[0] != _chunk_offset[0]) {     
            offset_offset[0] = chunk_offset[0] - _chunk_offset[0];
        }
        if (chunk_offset[1] != _chunk_offset[1]) {
            offset_offset[1] = chunk_offset[1] - _chunk_offset[1];
        }
        
        // If the player has switched chunks
        if (offset_offset != new int[2] { 0, 0 }) {
            int[] area_to_remove = new int[2];
            //area_to_remove[0] = 
        }
    }
    
    private void unloadChunkRow(int[] chunk_offset) {
        
    }
}
