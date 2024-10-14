using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class TimeLogger : MonoBehaviour
{
    public static TimeLogger Instance;

    // Timers
    public Timer vertexTimer;
    public Timer triangleTimer;
    public Timer uvTimer;
    public Timer textureTimer;
    public Timer textureTimer_calculation;
    public Timer textureTimer_data;
    public Timer meshApplyTimer;
    public Timer blendNoiseTimer;
    public Timer blendNoiseTimer_iteration;
    public Timer blendNoiseTimer_biome;
    public Timer chunkTimer;
    public Timer grassChunkTimer;
    public Timer normalCalcTimer;

    public Timer grass_chunk_points;
    public Timer grass_chunk_hits;
    public Timer grass_chunk_valid;
    public Timer grass_chunk_batch;

    public TimeLogger () {
        initialiseScript();
        initialiseTimers();
    }
    private void initialiseScript() {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }
    private void initialiseTimers() {
        vertexTimer = new Timer("Vertex");
        triangleTimer = new Timer("Triangle");
        uvTimer = new Timer("UV");
        textureTimer = new Timer("Texture");
        textureTimer_calculation = new Timer("Texture-Calculation");
        textureTimer_data = new Timer("Texture-Data");
        blendNoiseTimer = new Timer("Blend-Noise");
        blendNoiseTimer_biome = new Timer("Blend-Noise-Biome");
        blendNoiseTimer_iteration = new Timer("Blend-Noise-Iteration");
        chunkTimer = new Timer("Chunk");
        grassChunkTimer = new Timer("Grass Chunk");
        normalCalcTimer = new Timer("Normal Calculation");
        meshApplyTimer = new Timer("Mesh Apply");

        grass_chunk_valid = new Timer("GC - Validate");
        grass_chunk_batch = new Timer("GC - Batch");
        grass_chunk_hits = new Timer("GC - Hits");
        grass_chunk_points = new Timer("GC - Points");
    }

    public class Timer {
        string name;
        Stopwatch stopwatch = new Stopwatch();
        int count = 0;

        public Timer(string name) {
            this.name = name;
        }

        public void startTimer() {
            stopwatch.Start();
        }
        public void stopTimer() {
            stopwatch.Stop();
            count++;
        }
        public float getAverageTimeInMs() {
            return (float) stopwatch.ElapsedMilliseconds / count;
        }

        public void printMessage() {
            UnityEngine.Debug.Log("[Timer] " + name + "\n" +
                "Avereraged: " + getAverageTimeInMs() + "ms / chunk \n" +
                "Total: " + stopwatch.ElapsedMilliseconds + "ms \n" +
                "Iterations: " + count);
        }

        public void reset() {
            this.stopwatch.Restart();
        }
    }
}
