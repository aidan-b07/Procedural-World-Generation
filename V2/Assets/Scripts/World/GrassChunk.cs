using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public class GrassChunk
{
    public List<List<Matrix4x4>> grass_batches;
    public Vector3 world_position;

    public GrassChunk(Vector3 chunk_offset, float x_offset, float z_offset) {
        this.world_position = chunk_offset + new Vector3(x_offset, 0, z_offset);
        calculateGrassPositionsV2(chunk_offset, x_offset, z_offset);
    }


    private void calculateGrassPositionsV2(Vector3 chunk_offset, float x_offset, float z_offset) {
        this.grass_batches = new List<List<Matrix4x4>>();

        Vector3 grass_chunk_offset = new Vector3(x_offset, 0, z_offset);

        List<Vector2> points = new PoissonDiskSampling(WorldGenerator.Instance.chunk_grass_subdivision_offset, 2f).Sample(chunk_offset + grass_chunk_offset);

        var commands = new NativeArray<RaycastCommand>(points.Count, Allocator.TempJob);
        var results = new NativeArray<RaycastHit>(points.Count, Allocator.TempJob);

        // Create commands
        int count = 0;
        foreach (Vector2 p in points) {
            Vector3 o = (chunk_offset + new Vector3(p.x, 1000, p.y) + grass_chunk_offset);

            commands[count] = new RaycastCommand(o, Vector3.down, QueryParameters.Default);

            count++;
        }

        JobHandle handle = RaycastCommand.ScheduleBatch(commands, results, 1, 1, default(JobHandle));
        handle.Complete();
        commands.Dispose();



        int added_matrices = 0;
        this.grass_batches.Add(new List<Matrix4x4>());
        foreach (var hit in results) {
            if (hit.collider == null) continue;
            if (added_matrices > 1000) {
                this.grass_batches.Add(new List<Matrix4x4>());
                added_matrices = 0;
            }

            int hash = hit.point.GetHashCode();
            int z_roation = hash % 360;

            // Note the Vector3 position offset y = scale.z * 0.005
            this.grass_batches[this.grass_batches.Count - 1].Add(Matrix4x4.TRS(hit.point + new Vector3(0, 25, 0), Quaternion.Euler(90, 0, z_roation), new Vector3(4500, 500, 7500)));
            added_matrices++;
        }

        results.Dispose();

        Debug.Log("Positions calculated: " + this.grass_batches.Count);
    }
}
