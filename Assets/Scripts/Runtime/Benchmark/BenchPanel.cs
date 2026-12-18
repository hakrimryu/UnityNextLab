using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityNextLab.Grid;

namespace UnityNextLab.Benchmark;

public class BenchPanel : MonoBehaviour
{
    [SerializeField] private GridBoard _board;
    [SerializeField] private TMP_Text _label;
    [SerializeField] private int _iterations = 1000;

    // Reusable buffer to avoid allocation inside the measurement loop.
    private readonly List<Vector2Int> _result = new();

    // GC.GetAllocatedBytesForCurrentThread measures allocation bytes on the current thread directly.
    // RuntimeInformation.FrameworkDescription reports the actual .NET runtime name.
    // Unity 7 uses CoreCLR (.NET 10); Unity 6 (Mono) would report "Mono" instead and had a different GC.

    private void Start()
    {
        _label.text = $"Runtime: {RuntimeInformation.FrameworkDescription}\nPress the button to run.";
    }

    // Called by the Run A* x1000 button via persistent listener.
    public void Run()
    {
        var path = _board.Path;
        if (path.Count < 2)
        {
            _label.text = "No path to benchmark";
            return;
        }

        var start = path[0];
        var goal = path[path.Count - 1];
        var pathfinder = _board.Pathfinder;

        // Warm-up: two calls to trigger JIT compilation and internal buffer growth,
        // excluding these one-time costs from the measurement.
        pathfinder.FindPath(start, goal, _result);
        pathfinder.FindPath(start, goal, _result);

        // Capture baseline counters before the measured region.
        // No string interpolation, logging, or other allocation inside the loop.
        // Stopwatch is a class, so create it before the baseline is read.
        var sw = new Stopwatch();
        int gen0 = GC.CollectionCount(0);
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        sw.Start();

        for (int i = 0; i < _iterations; i++)
            pathfinder.FindPath(start, goal, _result);

        sw.Stop();

        long allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
        int gcCount = GC.CollectionCount(0) - gen0;

        // Label update outside the measured region.
        double ms = sw.Elapsed.TotalMilliseconds;
        _label.text = $"Runtime: {RuntimeInformation.FrameworkDescription}\nA* x{_iterations}: {ms:F2} ms\nPer run: {ms * 1000.0 / _iterations:F1} us\nGC gen0 collections: {gcCount}\nAllocated: {allocated} B";
    }
}
