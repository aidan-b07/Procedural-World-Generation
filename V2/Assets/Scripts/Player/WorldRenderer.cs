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
    public bool update = false;
    public bool update_foliage = false;
    public bool update_image_map = false;

    [HideInInspector]
    public Vector3 _chunk_position;
    [HideInInspector]
    public Dictionary<Vector3, Chunk> loaded_chunks = new Dictionary<Vector3, Chunk>();

    void Awake() {
        this.player = gameObject.GetComponent<PlayerScript>();
        this._chunk_position = floorToChunkPosition();

        loadChunks();
    }

    void Update() {
        updateChunks();
        updateChunksRealtime();
    }

    // <summary>
    // Initial loading of chunks. All runs at once to ensure they run before the player loads in
    private void loadChunks() {
        for (int i = -WorldProperties.Instance.map_size - 1; i <= WorldProperties.Instance.map_size; i++) {
            for (int j = -WorldProperties.Instance.map_size - 1; j <= WorldProperties.Instance.map_size; j++) {
                Vector3 chunk_offset = new Vector3(i * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST);

                if (!loaded_chunks.ContainsKey(chunk_offset)) {
                    GameObject chunk_obj = GameObject.Instantiate(chunk_prefab, chunk_offset, chunk_prefab.transform.rotation);
                    Chunk chunk = chunk_obj.GetComponent<Chunk>();
                    chunk.InitialiseScript(chunk_offset, 0, this);

                    loaded_chunks.Add(chunk_offset, chunk);
                }
            }
        }
    }

    private void updateChunksRealtime() {
        if (update) {
            StartCoroutine(UpdateChunksRealtimeStaggered());
            update = false;
        }
        if(update_foliage) {
            foreach (Chunk c in loaded_chunks.Values) {
                c.RECALC_STRUCTURES();
            }
            update_foliage = false;
        }

        if (update_image_map)
        {
            TerrainHandler.Instance.LoadImageMap();
            update_image_map = false;
        }
    }

    private IEnumerator UpdateChunksRealtimeStaggered() {
        foreach (Chunk c in loaded_chunks.Values) {
            c.realtime_reload();
            yield return null;
        }
    }

    // <summary>
    // Checks for chunk position changes
    // Loads any new chunks and unloads any old chunks
    private void updateChunks() {
        Vector3 chunk_position = floorToChunkPosition();

        // If the player has switched chunks
        if(_chunk_position.x != chunk_position.x || _chunk_position.z != chunk_position.z) {
            for (int i = -WorldProperties.Instance.map_size - 1; i <= WorldProperties.Instance.map_size; i++) {
                for (int j = -WorldProperties.Instance.map_size - 1; j <= WorldProperties.Instance.map_size; j++) {
                    Vector3 chunk_offset = new Vector3(i * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST);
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
    public Vector3 floorToChunkPosition() {
        float x = (Mathf.FloorToInt(transform.position.x / WorldProperties.Instance.CHUNK_POS_OFFSET_CONST)) * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST;
        float z = (Mathf.FloorToInt(transform.position.z / WorldProperties.Instance.CHUNK_POS_OFFSET_CONST)) * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST;
        return new Vector3(x, 0, z);
    }
    public Vector3 floorToGrassChunkPosition() {
        Vector3 chunk_pos = floorToChunkPosition();

        float x = Mathf.FloorToInt((transform.position.x - chunk_pos.x) / WorldProperties.Instance.chunk_grass_subdivision_offset) * WorldProperties.Instance.chunk_grass_subdivision_offset + chunk_pos.x;
        float z = Mathf.FloorToInt((transform.position.z - chunk_pos.z) / WorldProperties.Instance.chunk_grass_subdivision_offset) * WorldProperties.Instance.chunk_grass_subdivision_offset + chunk_pos.z;
        return new Vector3(x, 0, z);
    }
    #endregion
}
