using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PoissonDiskSampling {

    private PseudoRandom PseudoRandom;

    private int grid_length;          // How many cells in a length
    private float r = 200;             // Minimum distance between samples
    private float k = 30;             // Search limit
    public float _r = 10;
    public float _k = 30;
    const int n = 2;                // Dimensions of grid (2D)

    float cell_size;

    public PoissonDiskSampling(int grid_length) {
        this.PseudoRandom = PseudoRandom.Instance;
        this.grid_length = grid_length;
    }
    public PoissonDiskSampling(int grid_length, float r) {
        this.r = r;
        this.grid_length = grid_length;
        this.PseudoRandom = PseudoRandom.Instance;
    }

    public List<Vector2> Sample(Vector3 chunk_offset) {
        return Sample(chunk_offset.x, chunk_offset.z);
    }
    public List<Vector2> Sample(float chunk_x, float chunk_y) {

        // The final set of points to return
        List<Vector2> points = new List<Vector2>();

        // The currently "active" list of points
        List<Vector2> active_points = new List<Vector2>();

        // Create initial point
        Vector2 p0 = new Vector2(PseudoRandom.Generate((uint) chunk_x, (uint) chunk_y) % grid_length,
            (PseudoRandom.Generate((uint)chunk_y, (uint)chunk_x) % grid_length));

        Vector2[,] grid;
        this.cell_size = Mathf.FloorToInt(r / Mathf.Sqrt(n));

        int n_cells_length = Mathf.CeilToInt(grid_length / cell_size) + 1;  // How many cells in a length

        grid = new Vector2[n_cells_length, n_cells_length];

        insertPoint(grid, p0);
        points.Add(p0);
        active_points.Add(p0);

        while (active_points.Count > 0) {
            int random_index = PseudoRandom.Generate((uint) chunk_x, (uint) chunk_y) % active_points.Count;
            Vector2 p = active_points[random_index];

            bool found = false;
            for (int i = 0; i < k; i++) {
                float theta = PseudoRandom.Generate((uint) (chunk_y + i), (uint) (chunk_x + i)) % 360;
                float new_radius = PseudoRandom.Generate((uint)(chunk_x + i), (uint)(chunk_y + i)) % (r * 2) + r;
                float p_new_x = p.x + new_radius * Mathf.Cos(theta * Mathf.Deg2Rad);
                float p_new_z = p.y + new_radius * Mathf.Sin(theta * Mathf.Deg2Rad);

                Vector2 p_new = new Vector2(p_new_x, p_new_z);

                if (!isValidPoint(grid, n_cells_length, p_new, r)) {
                    continue;
                }

                points.Add(p_new);
                insertPoint(grid, p_new);
                active_points.Add(p_new);
                found = true;
                break;
            }

            if (!found) {
                active_points.Remove(p);
            }
        }

        return points;
    }
    private void insertPoint(Vector2[,] grid, Vector2 point) {

        // Calculate which cell the point falls in
        int xindex = Mathf.FloorToInt(point.x / cell_size);
        int yindex = Mathf.FloorToInt(point.y / cell_size);
        grid[xindex, yindex] = point;
    }

    private bool isValidPoint(Vector2[,] grid, int n_grid_cells_length, Vector2 p, float radius) {
        /* Make sure the point is on the screen */
        if (p.x < 0 || p.x >= grid_length || p.y < 0 || p.y >= grid_length)
            return false;

        /* Check neighboring eight cells */
        int xindex = Mathf.FloorToInt(p.x / cell_size);
        int yindex = Mathf.FloorToInt(p.y / cell_size);
        int i0 = Mathf.Max(xindex - 1, 0);
        int i1 = Mathf.Min(xindex + 1, n_grid_cells_length - 1);
        int j0 = Mathf.Max(yindex - 1, 0);
        int j1 = Mathf.Min(yindex + 1, n_grid_cells_length - 1);

        for (int i = i0; i <= i1; i++)
            for (int j = j0; j <= j1; j++)
                if (grid[i, j] != null)
                    if (Vector2.Distance(grid[i, j], p) < radius) {
                        return false;
                    }

        /* If we get here, return true */
        return true;
    }
}

public class SamplePoint {
    public Vector3 world_point;
    Vector2 point;
    Biome biome;
    StructureSize size;

    public SamplePoint(Vector3 world_point, Vector2 point, Biome[,] biomes, Chunk chunk, StructureSize size) {
        this.world_point = world_point;
        this.point = point;
        this.size = size;
        calculateClosestBiome(biomes, chunk);
    }

    private void calculateClosestBiome(Biome[,] biomes, Chunk chunk) {
        try {
            this.biome = chunk.data.biomes[Mathf.FloorToInt(point.x * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST_RECIP), Mathf.FloorToInt(point.y * WorldProperties.Instance.CHUNK_POS_OFFSET_CONST_RECIP)];
        } catch (IndexOutOfRangeException e) {
            Debug.Log("Error while referencing : " + Mathf.FloorToInt(point.x) + ", " + Mathf.FloorToInt(point.y));
        }
    }

    public GameObject placeObject(Chunk chunk) {
        GameObject o = biome.getStructure(world_point.GetHashCode(), size);

        if (o == null) return null;

        o = GameObject.Instantiate(o);
        
        o.transform.parent = chunk.gameObject.transform;
o.transform.position = world_point;

        return o;
    }
    public void placeTestObject(Chunk chunk) {
        GameObject o = WorldProperties.Instance.test_object;

        if (o == null) return;

        o = GameObject.Instantiate(o);

        o.transform.parent = chunk.gameObject.transform;
        o.transform.position = world_point;
    }
}

public enum StructureSize {
    LARGE, MEDIUM, SMALL
}