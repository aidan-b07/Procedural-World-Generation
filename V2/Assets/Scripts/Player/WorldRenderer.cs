using JetBrains.Annotations;
using System;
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
    [SerializeField]
    private GameObject chunk_prefab;

    // Reference vars
    private PlayerScript player;

    public Vector3 _chunk_position;
    public Dictionary<Vector3, Chunk> loaded_chunks = new Dictionary<Vector3, Chunk>();

    void Awake() {
        this.player = gameObject.GetComponent<PlayerScript>();
        this._chunk_position = floorToChunkPosition();

        loadChunks();
    }

    void Update() {

        /* Used to verify chunk loading
        string s = "";
        for(int i = 0; i < WorldGenerator.Instance.map_size * 2 + 1; i++) {
            s = s + "[ ";
            for (int j = 0; j < WorldGenerator.Instance.map_size * 2 + 1; j++) {
                if (loaded_chunks[i, j] == null) s = s + "N ";
                else s = s + "V ";
            }
            s = s + "]\n";
        }
        Debug.Log(s);
        */

        updateChunks();
    }

    private void loadChunks() {
        for (int i = -WorldGenerator.Instance.map_size - 1; i <= WorldGenerator.Instance.map_size; i++) {
            for (int j = -WorldGenerator.Instance.map_size - 1; j <= WorldGenerator.Instance.map_size; j++) {
                Vector3 chunk_offset = new Vector3(i * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);

                if (!loaded_chunks.ContainsKey(chunk_offset)) {
                    GameObject chunk_obj = GameObject.Instantiate(chunk_prefab, chunk_offset, chunk_prefab.transform.rotation);
                    Chunk chunk = chunk_obj.GetComponent<Chunk>();
                    chunk.InitialiseScript(chunk_offset, 0, this);

                    loaded_chunks.Add(chunk_offset, chunk);
                }
            }
        }

    }

    private void updateChunks() {
        Vector3 chunk_position = floorToChunkPosition();

        // If the player has switched chunks
        if(_chunk_position.x != chunk_position.x || _chunk_position.z != chunk_position.z) {
            for (int i = -WorldGenerator.Instance.map_size - 1; i <= WorldGenerator.Instance.map_size; i++) {
                for (int j = -WorldGenerator.Instance.map_size - 1; j <= WorldGenerator.Instance.map_size; j++) {
                    Vector3 chunk_offset = new Vector3(i * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
                    Vector3 chunk_world_position = chunk_position + chunk_offset;

                    if (!loaded_chunks.ContainsKey(chunk_world_position)) {
                        GameObject chunk_obj = GameObject.Instantiate(chunk_prefab, chunk_world_position, chunk_prefab.transform.rotation);
                        Chunk chunk = chunk_obj.GetComponent<Chunk>();
                        chunk.InitialiseScript(chunk_world_position, 0, this);

                        loaded_chunks.Add(chunk_world_position, chunk);
                    }
                }
            }
        }
    }

    #region Array Utils
    private Vector3 floorToChunkPosition() {
        float x = ((int) (transform.position.x / WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST)) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST;
        float z = ((int)(transform.position.z / WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST)) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST;
        return new Vector3(x, 0, z);
    }
    #endregion


    #region API
    public List<Chunk> getLoadedChunksInRadius(int radius) {
        return null;
    }
    #endregion
}
