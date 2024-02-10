using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public class GrassChunk
{
    private const int grid_length = 100;
    private const float grid_length_recip = 1 / 100f;

    public List<List<Matrix4x4>> grass_batches;
    public Vector3 world_position;

    public GrassChunk(Vector3 chunk_offset, float x_offset, float z_offset) {
        this.world_position = chunk_offset + new Vector3(x_offset, 0, z_offset);
        calculateGrassPositions(chunk_offset, x_offset, z_offset);
    }

    private void calculateGrassPositions(Vector3 chunk_offset, float x_offset, float z_offset) {
        this.grass_batches = new List<List<Matrix4x4>>();

        Vector2[] points = new Vector2[grid_length * grid_length];

        float step_size = WorldGenerator.Instance.chunk_grass_subdivision_offset / grid_length;
        Vector3 grass_chunk_offset = new Vector3(x_offset, 0, z_offset);
        for(int i = 0; i < grid_length; i++) {
            for(int j = 0; j < grid_length; j++) {
                Vector2 initial_position = new Vector2(i * WorldGenerator.Instance.chunk_grass_subdivision_offset * grid_length_recip, j * WorldGenerator.Instance.chunk_grass_subdivision_offset * grid_length_recip);

                float x_pos = chunk_offset.x + x_offset + i * step_size;
                float z_pos = chunk_offset.y + z_offset + j * step_size;

                float random_x = PseudoRandom.Instance.Generate((uint)(x_pos), (uint)(z_pos));
                float random_z = PseudoRandom.Instance.Generate((uint)(z_pos), (uint)(x_pos));

                Vector2 grass_offset = new Vector2(1f / (float)(random_x % 100), 1f / (float)(random_z % 100));

                points[j * grid_length + i] = initial_position + grass_offset;
            }
        }
        

        var commands = new NativeArray<RaycastCommand>(points.Length, Allocator.TempJob);
        var results = new NativeArray<RaycastHit>(points.Length, Allocator.TempJob);

        // Create commands
        int count = 0;
        foreach (Vector2 p in points) {
            Vector3 o = (chunk_offset + new Vector3(p.x, 1000, p.y) + grass_chunk_offset);

            commands[count] = new RaycastCommand(o, Vector3.down, QueryParameters.Default, distance: 2000f);

            count++;
        }

        JobHandle handle = RaycastCommand.ScheduleBatch(commands, results, 1, 1, default(JobHandle));
        handle.Complete();
        commands.Dispose();



        int added_matrices = 0;
        this.grass_batches.Add(new List<Matrix4x4>());
        foreach (var hit in results) {
            if (hit.collider == null) continue;
            if (added_matrices > 1023) {
                this.grass_batches.Add(new List<Matrix4x4>());
                added_matrices = 0;
            }

            int hash = hit.point.GetHashCode();
            int z_roation = hash % 360;
            float scale = ((hash % 200) - 100) * 0.01f;

            // Note the Vector3 position offset y = scale.z * 0.005
            this.grass_batches[this.grass_batches.Count - 1].Add(Matrix4x4.TRS(hit.point + new Vector3(0, 25, 0), Quaternion.Euler(90, 0, z_roation), new Vector3(30 , 50, 50)));
            added_matrices++;
        }

        results.Dispose();
    }
}
