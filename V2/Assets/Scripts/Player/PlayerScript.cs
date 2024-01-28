using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    /*
    [SerializeField]
    private WorldGenerator worldGenerator;
    [SerializeField]
    private GameObject cube;

    // Location vars
    private Vector3 chunk_rounded_position;
    private int[] chunk_offset = new int[2];

    private void Start() {
        chunk_rounded_position = getChunkRoundedPosition(transform.position);
        cube.transform.position = chunk_rounded_position;
    }

    // Update is called once per frame
    void Update()
    {
        //updateChunkBorder();
        updatePositionV2();
    }

    
    private void updatePositionV2() {
        if(hasChangedPosition()) {
            Vector3 _chunk_rounded_position = getChunkRoundedPosition(transform.position);

            for (int x = -worldGenerator.map_size; x < worldGenerator.map_size; x++) {
                for (int z = -worldGenerator.map_size; z < worldGenerator.map_size; z++) {
                    Vector3 chunk_offset = new Vector3(_chunk_rounded_position.x, 0, _chunk_rounded_position.z);

                    for(int i = 0; i < worldGenerator.loaded_chunks.Count; i++) {
                        if (worldGenerator.loaded_chunks[i].data.offset != chunk_offset) {
worldGenerator.loaded_chunks.Add(new Chunk(chunk_offset, 10));
                        }
                    }
                    
                }
            }
        }
    }
    private void updatePosition() {
        // Get current rounded position
        Vector3 _chunk_rounded_position = getChunkRoundedPosition(transform.position);

        // If player switched chunk
        if (chunk_rounded_position != _chunk_rounded_position) {
            Vector3 change_in_rounded_position = _chunk_rounded_position - chunk_rounded_position;

            if (change_in_rounded_position.x > 0) {
                // Remove bottom row
                int column_to_add = Mathf.FloorToInt(_chunk_rounded_position.z + worldGenerator.map_size * worldGenerator.CHUNK_POS_OFFSET_CONST);
                loadColumn(column_to_add);
            } else if (change_in_rounded_position.x < 0) {
                // Remove top row
                // Add bottom row
                int column_to_add = Mathf.FloorToInt(_chunk_rounded_position.z - worldGenerator.map_size * worldGenerator.CHUNK_POS_OFFSET_CONST);
                loadColumn(column_to_add);
            }

            if (change_in_rounded_position.z > 0) {
                // Remove left column
                int row_to_add = Mathf.FloorToInt(_chunk_rounded_position.x + worldGenerator.map_size * worldGenerator.CHUNK_POS_OFFSET_CONST);
                loadRow(row_to_add);
            } else if (change_in_rounded_position.z < 0) {
                // Remove right column
                int row_to_add = Mathf.FloorToInt(_chunk_rounded_position.x - worldGenerator.map_size * worldGenerator.CHUNK_POS_OFFSET_CONST);
                loadRow(row_to_add);
            }
        }

        chunk_rounded_position = _chunk_rounded_position;
    }

    private bool hasChangedPosition() {
        Vector3 _chunk_rounded_position = getChunkRoundedPosition(transform.position);

        if(chunk_rounded_position != _chunk_rounded_position) {
            return true;
        }

        return false;
    }

    private void loadRow(int world_position_z) {
        List<Chunk> chunks_to_add = new List<Chunk>();

        for (int x = -worldGenerator.map_size; x < worldGenerator.map_size; x++) {
            Vector3 chunk_offset = new Vector3(x * worldGenerator.CHUNK_POS_OFFSET_CONST, 0, world_position_z);

            if (checkDupeChunk(chunk_offset)) continue;

            chunks_to_add.Add(new Chunk(chunk_offset, worldGenerator.lod));
        }

        worldGenerator.loaded_chunks.AddRange(chunks_to_add);
    }
    private void loadColumn(int world_position_x) {
        List<Chunk> chunks_to_add = new List<Chunk>();

        for (int z = -worldGenerator.map_size; z < worldGenerator.map_size; z++) {
            Vector3 chunk_offset = new Vector3(world_position_x, 0, z * worldGenerator.CHUNK_POS_OFFSET_CONST);
            if (checkDupeChunk(chunk_offset)) continue;

            chunks_to_add.Add(new Chunk(chunk_offset, worldGenerator.lod));
        }

        worldGenerator.loaded_chunks.AddRange(chunks_to_add);
    }
    private bool checkDupeChunk(Vector3 chunk_offset) { 
        foreach(Chunk chunk in worldGenerator.loaded_chunks) {
            if(chunk.data.offset == chunk_offset) {
                Debug.Log("Dupe chunk found");
                chunk.chunk.transform.position += new Vector3(0, 100, 0);
                return true;
            }
        }

        return false;
    }

    private Vector3 getChunkRoundedPosition(Vector3 position) {
        int x = Mathf.FloorToInt(position.x / worldGenerator.CHUNK_POS_OFFSET_CONST);
        int z = Mathf.FloorToInt(position.z / worldGenerator.CHUNK_POS_OFFSET_CONST);

        return new Vector3(x, 0, z);
    }

    private void updateChunkBorder() {
        Vector3 _chunk_rounded_position = getChunkRoundedPosition(transform.position);

        if(_chunk_rounded_position != chunk_rounded_position) {
            Debug.Log("Switched chunk\n" + "Previous chunk: " + chunk_rounded_position + "\nCurrent Chunk: " + _chunk_rounded_position);
        }

        this.chunk_rounded_position = _chunk_rounded_position;
    }
    */
}

public class Temp : MonoBehaviour {
    void Awake() {

    }


}