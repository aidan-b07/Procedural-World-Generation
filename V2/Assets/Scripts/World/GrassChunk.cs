using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public class GrassChunk {
    private const int grid_length = 100;
    private const float grid_length_recip = 1 / 100f;

    public Chunk parent;
    public List<List<Matrix4x4>> grass_batches;
    public Vector3 world_position;
    public Vector3 chunk_offset;
    public Vector3 grass_chunk_offset;
    public float x_offset;
    public float z_offset;
    public bool isLoaded = false;

    public GrassChunk(Vector3 chunk_offset, float x_offset, float z_offset, Chunk parent) {
        this.world_position = chunk_offset + new Vector3(x_offset, 0, z_offset);
        this.grass_batches = new List<List<Matrix4x4>>();
        this.chunk_offset = chunk_offset;
        this.grass_chunk_offset = new Vector3(x_offset, 0, z_offset);
        this.x_offset = x_offset;
        this.z_offset = z_offset;
        this.parent = parent;
    }

    public async void Calculate() {
        while (!parent.data.isLoaded) {
            await Task.Delay(1000);
        }

        Vector2[] points = await calculateGridPositions();
        RaycastHit[] hits = await performRaycast(points);
        List<Vector3> valid_hits = await validateRaycastHits(hits);
        await Task.Run(async () => {
            await batchResults(valid_hits);
        });

        isLoaded = true;
    }
    public async void CalculateDebug() {
        while (!parent.data.isLoaded) {
            await Task.Delay(1000);
        }

        TimeLogger.Instance.grass_chunk_points.startTimer();
        Vector2[] points = await calculateGridPositions();
        TimeLogger.Instance.grass_chunk_points.stopTimer();

        TimeLogger.Instance.grass_chunk_hits.startTimer();
        RaycastHit[] hits = await performRaycast(points);
        TimeLogger.Instance.grass_chunk_hits.stopTimer();

        TimeLogger.Instance.grass_chunk_valid.startTimer();
        List<Vector3> valid_hits = await validateRaycastHits(hits);
        TimeLogger.Instance.grass_chunk_valid.stopTimer();

        TimeLogger.Instance.grass_chunk_batch.startTimer();
        await Task.Run(async () => {
            await batchResults(valid_hits);
        });
        TimeLogger.Instance.grass_chunk_batch.stopTimer();

        isLoaded = true;
    }

    private async Task<Vector2[]> calculateGridPositions() {
        NativeArray<Vector2> points = new NativeArray<Vector2>(grid_length * grid_length, Allocator.TempJob);

        float step_size = WorldProperties.Instance.chunk_grass_subdivision_offset / grid_length;

        // Schedule the job
        GrassPositionJob job = new GrassPositionJob {
            chunkOffset = chunk_offset,
            xOffset = x_offset,
            zOffset = z_offset,
            stepSize = step_size,
            gridLengthRecip = grid_length_recip,
            gridLength = grid_length,
            points = points
        };
        JobHandle jobHandle = job.Schedule(grid_length * grid_length, 64);

        // Wait for the job to complete
        jobHandle.Complete();

        Vector2[] points_array = points.ToArray();
        points.Dispose();

        return points_array;
    }
    private struct GrassPositionJob : IJobParallelFor {
        [ReadOnly] public Vector3 chunkOffset;
        [ReadOnly] public float xOffset;
        [ReadOnly] public float zOffset;
        [ReadOnly] public float stepSize;
        [ReadOnly] public float gridLengthRecip;
        [ReadOnly] public float gridLength;
        public NativeArray<Vector2> points;

        public void Execute(int index) {
            int i = (int)(index / gridLength);
            int j = (int)(index % gridLength);

            Vector2 initialPosition = new Vector2(i * WorldProperties.Instance.chunk_grass_subdivision_offset * gridLengthRecip, j * WorldProperties.Instance.chunk_grass_subdivision_offset * gridLengthRecip);
            float xPosition = chunkOffset.x + xOffset + i * WorldProperties.Instance.chunk_grass_subdivision_offset * gridLengthRecip;
            float zPosition = chunkOffset.z + zOffset + j * WorldProperties.Instance.chunk_grass_subdivision_offset * gridLengthRecip;

            float randomX = PseudoRandom.Instance.Generate((uint)(xPosition), (uint)(zPosition));
            float randomZ = PseudoRandom.Instance.Generate((uint)(zPosition), (uint)(xPosition));

            Vector2 grassOffset = new Vector2(1f / (float)(randomX % 100), 1f / (float)(randomZ % 100));

            points[index] = initialPosition + grassOffset;
        }
    }
    private async Task<RaycastHit[]> performRaycast(Vector2[] points) {
        // Process the results
        var commands = new NativeArray<RaycastCommand>(points.Length, Allocator.TempJob);
        var results = new NativeArray<RaycastHit>(points.Length, Allocator.TempJob);

        for (int i = 0; i < points.Length; i++) {
            Vector3 o = chunk_offset + new Vector3(points[i].x, 1000, points[i].y) + grass_chunk_offset;
            commands[i] = new RaycastCommand(o, Vector3.down, QueryParameters.Default, distance: 2000f);
        }

        // Schedule the raycast job
        JobHandle raycastHandle = RaycastCommand.ScheduleBatch(commands, results, 1, 1, default(JobHandle));
        raycastHandle.Complete();

        RaycastHit[] results_array = results.ToArray();

        commands.Dispose();
        results.Dispose();

        return results_array;
    }
    private async Task<List<Vector3>> validateRaycastHits(RaycastHit[] hits) {
        List<Vector3> valid_hits = new List<Vector3>();

        foreach (var hit in hits) {
            if (hit.collider == null) continue;
            if (Vector3.Angle(Vector3.up, hit.normal) > 40) continue;
                valid_hits.Add(hit.point);
        }

        return valid_hits;
    }
    private async Task batchResults(List<Vector3> results) {
        NativeArray<Vector3> raw_positions = new NativeArray<Vector3>(results.Count, Allocator.TempJob);
        NativeArray<Matrix4x4> positions = new NativeArray<Matrix4x4>(results.Count, Allocator.TempJob);

        for (int i = 0; i < results.Count; i++) {
            raw_positions[i] = results[i];
        }

        BatchCalculationJob job = new BatchCalculationJob {
            raw_positions = raw_positions,
            positions = positions,
        };

        JobHandle handle = job.Schedule(raw_positions.Length, 64);
        handle.Complete();

        raw_positions.Dispose();


        int added_matrices = 0;
        this.grass_batches.Add(new List<Matrix4x4>());
        foreach (Matrix4x4 matrix in positions) {
            if (added_matrices > 1023) {
                this.grass_batches.Add(new List<Matrix4x4>());
                added_matrices = 0;
            }

            this.grass_batches[this.grass_batches.Count - 1].Add(matrix);
            added_matrices++;
        }

        positions.Dispose();
    }
    private struct BatchCalculationJob : IJobParallelFor {
        [ReadOnly]
        public NativeArray<Vector3> raw_positions;
        [WriteOnly]
        public NativeArray<Matrix4x4> positions;

        public void Execute(int index) {
            int hash = raw_positions[index].GetHashCode();
            int z_rotation = hash % 360;
            float scale = ((hash % 200) - 100) * 0.01f;

            positions[index] = Matrix4x4.TRS(raw_positions[index] + new Vector3(0, 25, 0), Quaternion.Euler(90, 0, z_rotation), new Vector3(30, 50, 50));
        }
    }
}