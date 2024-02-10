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

    // Chunk data vars
    public Chunk[,] loaded_chunks;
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
        Vector3 chunk_position = floorToChunkPosition(player.transform);



        for (int i = 0; i < 2 * WorldGenerator.Instance.map_size + 1; i++) {
            for (int j = 0; j < 2 * WorldGenerator.Instance.map_size + 1; j++) {

                Vector3 chunk_offset = new Vector3((i - WorldGenerator.Instance.map_size) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, (j - WorldGenerator.Instance.map_size) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
                GameObject chunk_obj = GameObject.Instantiate(chunk_prefab, chunk_offset, chunk_prefab.transform.rotation);
                Chunk chunk = chunk_obj.GetComponent<Chunk>();
                chunk.InitialiseScript(chunk_offset, 0, this);
                chunk.run_async();
                loaded_chunks[i, j] = chunk;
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

            #region Load chunk differences
            // If the player has moved positively through the x axis
            // -1 X X X O X X X +1
            // So wipe out left side and add right side
            if (difference_x > WorldGenerator.Instance.map_size) {
                //StartCoroutine(loadPositiveColumn(chunk_position));
            } else if(difference_x < -WorldGenerator.Instance.map_size) {
                //StartCoroutine(loadNegativeColumn(chunk_position));
            }

            if(difference_z > WorldGenerator.Instance.map_size) {
                loadPositiveRow(chunk_position);
            } else if(difference_z < -WorldGenerator.Instance.map_size) {
                //StartCoroutine(loadNegativeRow(chunk_position));
            }
            #endregion

            point.transform.position = chunk_position;
            point2.transform.position = chunk_position + new Vector3(WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
            _chunk_position = chunk_position;
        }
    }

    #region Array Utils
    private int modifyCounter(int count, int amount) {
        if(count + amount < 0) {
            return WorldGenerator.Instance.map_size * 2 - (amount + count);
        } else if(count + amount > WorldGenerator.Instance.map_size * 2) {
            return 0 + (count + amount - WorldGenerator.Instance.map_size * 2);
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
    #endregion


    #region Load Chunk Array
    private IEnumerator loadPositiveColumn(Vector3 chunk_position) {
        TimeLogger.Instance.vertexTimer.reset();
        TimeLogger.Instance.triangleTimer.reset();
        TimeLogger.Instance.uvTimer.reset();
        TimeLogger.Instance.textureTimer.reset();
        TimeLogger.Instance.vertexTimer.reset();
        TimeLogger.Instance.grassChunkTimer.reset();
        TimeLogger.Instance.normalCalcTimer.reset();

        int _left_most_pointer = left_most_pointer;
        left_most_pointer = modifyCounter(left_most_pointer, 1);

        for (int j = -WorldGenerator.Instance.map_size + -1; j < WorldGenerator.Instance.map_size; j++) {
            int index = j + WorldGenerator.Instance.map_size + 1;

            GameObject.DestroyImmediate(loaded_chunks[_left_most_pointer, index].gameObject);

            Vector3 chunk_offset = new Vector3((WorldGenerator.Instance.map_size - 1) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
            Chunk chunk = new Chunk(chunk_position + chunk_offset, WorldGenerator.Instance.lod);
            loaded_chunks[_left_most_pointer, index] = chunk;

            yield return null;
        }

        TimeLogger.Instance.vertexTimer.printMessage();
        TimeLogger.Instance.triangleTimer.printMessage();
        TimeLogger.Instance.uvTimer.printMessage();
        TimeLogger.Instance.textureTimer.printMessage();
        TimeLogger.Instance.vertexTimer.printMessage();
        TimeLogger.Instance.grassChunkTimer.printMessage();
        TimeLogger.Instance.normalCalcTimer.printMessage();
    }
    private IEnumerator loadNegativeColumn(Vector3 chunk_position) {
        left_most_pointer = modifyCounter(left_most_pointer, -1);
        int _left_most_pointer = left_most_pointer;


        for (int j = -WorldGenerator.Instance.map_size + -1; j < WorldGenerator.Instance.map_size; j++) {
            int index = j + WorldGenerator.Instance.map_size + 1;

            GameObject.DestroyImmediate(loaded_chunks[_left_most_pointer, index].gameObject);

            Vector3 chunk_offset = new Vector3((-WorldGenerator.Instance.map_size - 1) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, j * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
            Chunk chunk = new Chunk(chunk_position + chunk_offset, WorldGenerator.Instance.lod);
            loaded_chunks[_left_most_pointer, index] = chunk;

            yield return null;
        }
    }
    private void loadPositiveRow(Vector3 chunk_position) {
        int _bottom_most_pointer = bottom_most_pointer;
        bottom_most_pointer = modifyCounter(bottom_most_pointer, 1);

        for (int i = -WorldGenerator.Instance.map_size; i <= WorldGenerator.Instance.map_size; i++) {
            int index = i + WorldGenerator.Instance.map_size;
            GameObject.DestroyImmediate(loaded_chunks[index, _bottom_most_pointer].gameObject);

            Vector3 chunk_offset = new Vector3(i * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, chunk_position.z + (WorldGenerator.Instance.map_size) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
            GameObject chunk_obj = GameObject.Instantiate(chunk_prefab, chunk_offset, chunk_prefab.transform.rotation);
            Chunk chunk = chunk_obj.GetComponent<Chunk>();
            chunk.InitialiseScript(chunk_offset, 0, this);
            loaded_chunks[index, _bottom_most_pointer] = chunk;

        }
    }
    private IEnumerator loadNegativeRow(Vector3 chunk_position) {
        bottom_most_pointer = modifyCounter(bottom_most_pointer, -1);
        int _bottom_most_pointer = bottom_most_pointer;

        for (int i = -WorldGenerator.Instance.map_size + -1; i < WorldGenerator.Instance.map_size; i++) {
            int index = i + WorldGenerator.Instance.map_size + 1;

            GameObject.DestroyImmediate(loaded_chunks[index, _bottom_most_pointer].gameObject);

            Vector3 chunk_offset = new Vector3(i * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST, 0, (-WorldGenerator.Instance.map_size - 1) * WorldGenerator.Instance.CHUNK_POS_OFFSET_CONST);
            Chunk chunk = new Chunk(chunk_position + chunk_offset, WorldGenerator.Instance.lod);
            loaded_chunks[index, _bottom_most_pointer] = chunk;

            yield return null;
        }
    }
    #endregion

    #region API
    public List<Chunk> getLoadedChunksInRadius(int radius) {
        if(radius > WorldGenerator.Instance.map_size) {
            Debug.LogWarning("Radius must be less than map size.");
            return null;
        }

        int start_x = modifyCounter(left_most_pointer, WorldGenerator.Instance.map_size - radius);
        int start_y = modifyCounter(left_most_pointer, WorldGenerator.Instance.map_size - radius);

        List<Chunk> chunks = new List<Chunk>();

        int index_x = start_x;
        for (int i = 0; i < 1 + 2 * radius; i++) {
            int index_y = start_y;
            for (int j = 0; j < 1 + 2 * radius; j++) {

                chunks.Add(loaded_chunks[index_x, index_y]);
                index_y = modifyCounter(index_y, 1);
            }

            index_x = modifyCounter(index_x, 1);
        }

        return chunks;
    }
    public Chunk getCentreLoadedChunk() {
        int centre_x = modifyCounter(left_most_pointer, WorldGenerator.Instance.map_size);
        int centre_y = modifyCounter(bottom_most_pointer, WorldGenerator.Instance.map_size);

        return loaded_chunks[centre_x, centre_y];
    }
    #endregion
}
