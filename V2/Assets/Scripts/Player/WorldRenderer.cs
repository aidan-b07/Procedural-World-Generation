using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldRenderer : MonoBehaviour
{
    // Test vars
    [SerializeField]
    private GameObject point;
    [SerializeField]
    private GameObject point2;

    // Reference vars
    private PlayerScript player;

    // Chunk data vars
    private Chunk[,] loaded_chunks;
    private int left_most_pointer = 0;
    private int bottom_most_pointer = 0;
    // Player vars
    private Vector3 _chunk_position;

    void Awake() {
        this.player = gameObject.GetComponent<PlayerScript>();
        this.loaded_chunks = new Chunk[WorldGenerator.Instance.map_size * 2 + 1, WorldGenerator.Instance.map_size * 2 + 1];

        loadChunks();
    }

    void Update() {
        updateChunks();
    }

    private void loadChunks() {
        Vector3 chunk_position = floorToChunkPosition(player.transform);

        for (int i = -WorldGenerator.Instance.map_size + -1; i < WorldGenerator.Instance.map_size; i++) {
            for (int j = -WorldGenerator.Instance.map_size + -1; j < WorldGenerator.Instance.map_size; j++) {
                loaded_chunks[i + WorldGenerator.Instance.map_size + 1, j + WorldGenerator.Instance.map_size + 1] = 
                    new Chunk(chunk_position + new Vector3(
                        i * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST,
                        0, 
                        j * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST), WorldGenerator.Instance.lod);
            }
        }
    }

    private void updateChunks() {
        Vector3 chunk_position = floorToChunkPosition(player.transform);

        // If the player has switched chunks
        if(_chunk_position.x != chunk_position.x || _chunk_position.z != chunk_position.z) {

            // Check if the player has moved
            int difference_x = Mathf.FloorToInt(chunk_position.x - _chunk_position.x);
            int difference_z = Mathf.FloorToInt(chunk_position.z - _chunk_position.z);

            // If the player has moved positively through the x axis
            // -1 X X X O X X X +1
            // So wipe out left side and add right side
            if (difference_x > WorldGenerator.Instance.map_size) {
                for(int j = -WorldGenerator.Instance.map_size + -1; j < WorldGenerator.Instance.map_size; j++) {
                    int index = j + WorldGenerator.Instance.map_size + 1;

                    GameObject.DestroyImmediate(loaded_chunks[left_most_pointer, index].chunk) ;
                    loaded_chunks[left_most_pointer, index] = new Chunk(chunk_position + new Vector3((WorldGenerator.Instance.map_size - 1) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST), WorldGenerator.Instance.lod);
                }

                left_most_pointer = modifyCounter(left_most_pointer, 1);
            }
            else if(difference_x < -WorldGenerator.Instance.map_size) {
                left_most_pointer = modifyCounter(left_most_pointer, -1);
                for (int j = -WorldGenerator.Instance.map_size + -1; j < WorldGenerator.Instance.map_size; j++) {
                    int index = j + WorldGenerator.Instance.map_size + 1;

                    GameObject.DestroyImmediate(loaded_chunks[left_most_pointer, index].chunk);
                    loaded_chunks[left_most_pointer, index] = new Chunk(chunk_position + new Vector3((-1 -WorldGenerator.Instance.map_size) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST), WorldGenerator.Instance.lod);
                }
            }

            // If the player has moved positively through the z axis
            // So wipe out bottom side and add right side
            if (difference_z > WorldGenerator.Instance.map_size) {
                for (int i = -WorldGenerator.Instance.map_size + -1; i < WorldGenerator.Instance.map_size; i++) {
                    int index = i + WorldGenerator.Instance.map_size + 1;

                    GameObject.DestroyImmediate(loaded_chunks[index, bottom_most_pointer].chunk);
                    loaded_chunks[index, bottom_most_pointer] = new Chunk(chunk_position + new Vector3(i * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, (WorldGenerator.Instance.map_size - 1) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST), WorldGenerator.Instance.lod);
                }

                bottom_most_pointer = modifyCounter(bottom_most_pointer, 1);
            } 
            else if (difference_z < -WorldGenerator.Instance.map_size) {
                bottom_most_pointer = modifyCounter(bottom_most_pointer, -1);
                for (int i = -WorldGenerator.Instance.map_size + -1; i < WorldGenerator.Instance.map_size; i++) {
                    int index = i + WorldGenerator.Instance.map_size + 1;

                    GameObject.DestroyImmediate(loaded_chunks[index, bottom_most_pointer].chunk);
                    loaded_chunks[index, bottom_most_pointer] = new Chunk(chunk_position + new Vector3(i * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, (-1 - WorldGenerator.Instance.map_size) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST), WorldGenerator.Instance.lod);
                }
            }

            point.transform.position = chunk_position;
            point2.transform.position = chunk_position + new Vector3(WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
            _chunk_position = chunk_position;
        }
    }

    private int modifyCounter(int count, int amount) {
        if(count + amount < 0) {
            return WorldGenerator.Instance.map_size * 2;
        } else if(count + amount > WorldGenerator.Instance.map_size * 2) {
            return 0;
        }
        else {
            return count + amount;
        }
    }

    private Vector3 floorToChunkPosition(Transform pos) {
        float x = ((int) (pos.position.x / WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST)) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST;
        float z = ((int)(pos.position.z / WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST)) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST;
        return new Vector3(x, 0, z);
    }

}
