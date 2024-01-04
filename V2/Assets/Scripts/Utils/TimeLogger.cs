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
                "Iterations: " + count);
        }
    }
}
