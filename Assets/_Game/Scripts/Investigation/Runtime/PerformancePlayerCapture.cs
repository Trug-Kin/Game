using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace ConRoi.Development.Testing
{
    // Passive standalone diagnostics, absent unless explicitly enabled by CLI.
    // No GameObject/component/ref/pose/quality/settings authoring or gameplay commands.
    public static class PerformancePlayerCapture
    {
        static readonly string[] Names = { "Main Thread", "Render Thread", "GPU Frame Time", "Draw Calls Count", "SetPass Calls Count", "GC Allocated In Frame", "Gfx Used Memory", "Gfx.WaitForPresentOnGfxThread", "WaitForTargetFPS" };
        static readonly Dictionary<string, ProfilerRecorder> counters = new Dictionary<string, ProfilerRecorder>();
        static readonly HashSet<string> consumed = new HashSet<string>();
        static readonly FrameTiming[] timings = new FrameTiming[1];
        static string root, source, output;
        static double nextPoll, start, previous, warmup, duration;
        static bool active;
        static long requestStamp;
        static JObject metadata, request;
        static List<Row> rows;
        struct Row
        {
            public int frame, width, height, timingCount;
            public bool focused;
            public double elapsed, wall, unity, ftCpu, ftMain, ftPresent, ftRender, ftGpu;
            public ulong ftStamp;
            public long cpu, render, gpu, draws, setPass, gc, gfx, allocated, reserved, mono, presentWait, targetWait;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EnableRequestedCapture()
        {
            if (Application.isEditor) return;
            var args = Environment.GetCommandLineArgs();
            int ri = Array.IndexOf(args, "-conroi-performance-root"), si = Array.IndexOf(args, "-conroi-performance-source");
            if (ri < 0) return;
            if (ri + 1 >= args.Length || si < 0 || si + 1 >= args.Length || args[si + 1].Length != 40 || !args[si + 1].All(Uri.IsHexDigit))
                throw new InvalidOperationException("Performance diagnostics require output directory and full source SHA");
            root = Path.GetFullPath(args[ri + 1]); source = args[si + 1]; Directory.CreateDirectory(root);
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            if (!Insert(ref loop)) throw new InvalidOperationException("PostLateUpdate missing");
            PlayerLoop.SetPlayerLoop(loop); Application.quitting += Quit;
        }
        static bool Insert(ref PlayerLoopSystem loop)
        {
            if (loop.type == typeof(UnityEngine.PlayerLoop.PostLateUpdate))
            {
                var list = loop.subSystemList.ToList(); list.Add(new PlayerLoopSystem { type = typeof(PerformancePlayerCapture), updateDelegate = Tick }); loop.subSystemList = list.ToArray(); return true;
            }
            if (loop.subSystemList != null) for (int i = 0; i < loop.subSystemList.Length; i++) if (Insert(ref loop.subSystemList[i])) return true;
            return false;
        }
        static void Remove(ref PlayerLoopSystem loop)
        {
            if (loop.subSystemList == null) return;
            loop.subSystemList = loop.subSystemList.Where(x => x.type != typeof(PerformancePlayerCapture)).ToArray();
            for (int i = 0; i < loop.subSystemList.Length; i++) Remove(ref loop.subSystemList[i]);
        }
        static double Now => (double)System.Diagnostics.Stopwatch.GetTimestamp() / System.Diagnostics.Stopwatch.Frequency;
        static void Tick()
        {
            if (active) { Sample(); return; }
            if (Now < nextPoll) return;
            nextPoll = Now + 1; // Polling and parsing stop completely throughout warmup/measurement.
            string path = Path.Combine(root, "capture.command.json");
            if (!File.Exists(path)) return;
            long stamp = File.GetLastWriteTimeUtc(path).Ticks;
            if (stamp == requestStamp) return;
            requestStamp = stamp;
            try
            {
                request = JObject.Parse(File.ReadAllText(path)); string nonce = (string)request["nonce"];
                if (nonce == null || nonce.Length != 32 || !nonce.All(Uri.IsHexDigit)) throw new InvalidOperationException("Invalid nonce");
                if (!consumed.Add(nonce)) return;
                output = Path.Combine(root, nonce); if (Directory.Exists(output)) return;
                Directory.CreateDirectory(output); Begin(nonce);
            }
            catch (Exception ex)
            {
                active = false; DisposeCounters();
                if (!string.IsNullOrEmpty(output) && Directory.Exists(output)) File.WriteAllText(Path.Combine(output, "error.json"), new JObject { ["status"] = "FAIL", ["error"] = ex.ToString() }.ToString());
                Debug.LogException(ex);
            }
        }
        static void Begin(string nonce)
        {
            warmup = (double)request["warmupSeconds"]; duration = (double)request["durationSeconds"];
            if ((string)request["sourceSha"] != source || double.IsNaN(warmup) || double.IsInfinity(warmup) || warmup < 10 || warmup > 120 || double.IsNaN(duration) || double.IsInfinity(duration) || duration < 30 || duration > 180)
                throw new InvalidOperationException("Invalid source/duration");
            if (Screen.width != 1280 || Screen.height != 720 || QualitySettings.names[QualitySettings.GetQualityLevel()] != "PC" || QualitySettings.vSyncCount != 0 || SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Direct3D11)
                throw new InvalidOperationException("Require existing720p/PC/vsync0/DX11; diagnostic does not set them");
            var available = new List<ProfilerRecorderHandle>(); ProfilerRecorderHandle.GetAvailable(available); var descriptions = new JArray(); counters.Clear();
            foreach (string name in Names)
            {
                var found = available.Where(h => ProfilerRecorderHandle.GetDescription(h).Name == name)
                    .Where(h => name != "Draw Calls Count" || ProfilerRecorderHandle.GetDescription(h).Category.Name == "Render").ToArray();
                if (found.Length == 0) { descriptions.Add(new JObject { ["name"] = name, ["available"] = false }); continue; }
                var desc = ProfilerRecorderHandle.GetDescription(found[0]); var recorder = ProfilerRecorder.StartNew(desc.Category, name, 1); counters[name] = recorder;
                descriptions.Add(new JObject { ["name"] = name, ["available"] = recorder.Valid, ["category"] = desc.Category.Name, ["unit"] = desc.UnitType.ToString() });
            }
            var cameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude).Where(c => c.enabled && c.gameObject.scene.IsValid());
            metadata = new JObject {
                ["captureKind"] = "WindowsPlayer", ["nonce"] = nonce, ["sourceSha"] = source, ["request"] = request.DeepClone(), ["utc"] = DateTime.UtcNow.ToString("O"),
                ["scope"] = "Windows standalone Player, opt-in instrumented diagnostics; not Editor, no gameplay or authoring writes", ["unity"] = Application.unityVersion, ["developmentBuild"] = Debug.isDebugBuild,
                ["runtimeAssemblySha256"] = HashFile(typeof(PerformancePlayerCapture).Assembly.Location), ["scene"] = SceneManager.GetActiveScene().path,
                ["width"] = Screen.width, ["height"] = Screen.height, ["quality"] = QualitySettings.names[QualitySettings.GetQualityLevel()], ["vSyncCount"] = QualitySettings.vSyncCount, ["targetFrameRate"] = Application.targetFrameRate,
                ["graphicsApi"] = SystemInfo.graphicsDeviceType.ToString(), ["graphicsVersion"] = SystemInfo.graphicsDeviceVersion, ["gpu"] = SystemInfo.graphicsDeviceName, ["gpuCapacityMiB"] = SystemInfo.graphicsMemorySize,
                ["cpu"] = SystemInfo.processorType, ["cpuThreads"] = SystemInfo.processorCount, ["systemMemoryMiB"] = SystemInfo.systemMemorySize, ["os"] = SystemInfo.operatingSystem,
                ["frameTimingFeatureEnabled"] = FrameTimingManager.IsFeatureEnabled(), ["counters"] = descriptions,
                ["camerasBefore"] = new JArray(cameras.Select(c => new JObject { ["name"] = c.name, ["position"] = c.transform.position.ToString("F5"), ["rotation"] = c.transform.rotation.ToString("F5"), ["fieldOfView"] = c.fieldOfView, ["pixelWidth"] = c.pixelWidth, ["pixelHeight"] = c.pixelHeight })),
                ["definitions"] = "wall_ms = consecutive end-of-PlayerLoop Stopwatch intervals. Main Thread inclusive marker can include waits; wait markers can overlap, so CPU active is NOT derived. FrameTiming values are optional latest samples with timestamp (may lag/repeat); missing samples=-1. Legacy batches column means Render Draw Calls Count. GC/allocated/reserved/mono/gfx = whole Player including diagnostics, not process RSS or VRAM residency. Zero timings not proof of zero work.",
                ["processWorkingSetBytesBefore"] = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64,
                ["observer"] = "No per-frame JSON/CSV or filesystem polling during measurement; preallocated rows. Callbacks only active with explicit CLI flags. No settings/camera/ref changes."
            };
            File.WriteAllText(Path.Combine(output, "metadata.json"), metadata.ToString()); rows = new List<Row>(65536); previous = 0; start = Now; active = true;
        }
        static long Counter(int i) => counters.TryGetValue(Names[i], out var c) && c.Valid ? c.LastValue : -1;
        static void Sample()
        {
            double now = Now, elapsed = now - start;
            if (elapsed < warmup) { previous = now; return; }
            if (elapsed >= warmup + duration) { Finish("CAPTURED; coverage/environment validation required"); return; }
            uint count = 0;
            if (FrameTimingManager.IsFeatureEnabled()) { FrameTimingManager.CaptureFrameTimings(); count = FrameTimingManager.GetLatestTimings(1, timings); }
            var ft = count > 0 ? timings[0] : default;
            if (previous > 0) rows.Add(new Row { frame = Time.frameCount, elapsed = elapsed - warmup, wall = (now - previous) * 1000, unity = Time.unscaledDeltaTime * 1000, width = Screen.width, height = Screen.height, focused = Application.isFocused,
                cpu = Counter(0), render = Counter(1), gpu = Counter(2), draws = Counter(3), setPass = Counter(4), gc = Counter(5), gfx = Counter(6), presentWait = Counter(7), targetWait = Counter(8),
                allocated = Profiler.GetTotalAllocatedMemoryLong(), reserved = Profiler.GetTotalReservedMemoryLong(), mono = Profiler.GetMonoUsedSizeLong(), timingCount = (int)count, ftStamp = count > 0 ? ft.frameStartTimestamp : 0,
                ftCpu = count > 0 ? ft.cpuFrameTime : -1, ftMain = count > 0 ? ft.cpuMainThreadFrameTime : -1, ftPresent = count > 0 ? ft.cpuMainThreadPresentWaitTime : -1, ftRender = count > 0 ? ft.cpuRenderThreadFrameTime : -1, ftGpu = count > 0 ? ft.gpuFrameTime : -1 });
            previous = now;
        }
        static string N(double v) => v.ToString("F8", CultureInfo.InvariantCulture);
        static void Finish(string status)
        {
            if (!active) return; active = false; DisposeCounters(); string csv = Path.Combine(output, "frames.csv");
            using (var writer = new StreamWriter(csv))
            {
                writer.NewLine = "\n";
                writer.WriteLine("frame,elapsed_s,wall_ms,unity_ms,width,height,focused,cpu_ns,render_ns,gpu_ns,batches,setpass,gc_bytes,gfx_bytes,allocated_bytes,reserved_bytes,mono_bytes,present_wait_ns,target_wait_ns,ft_count,ft_timestamp,ft_cpu_ms,ft_main_ms,ft_presentwait_ms,ft_render_ms,ft_gpu_ms");
                foreach (var v in rows) writer.WriteLine(string.Join(",", v.frame, N(v.elapsed), N(v.wall), N(v.unity), v.width, v.height, v.focused ? 1 : 0, v.cpu, v.render, v.gpu, v.draws, v.setPass, v.gc, v.gfx, v.allocated, v.reserved, v.mono, v.presentWait, v.targetWait, v.timingCount, v.ftStamp, N(v.ftCpu), N(v.ftMain), N(v.ftPresent), N(v.ftRender), N(v.ftGpu)));
            }
            metadata["status"] = status; metadata["frameCount"] = rows.Count; metadata["endedUtc"] = DateTime.UtcNow.ToString("O"); metadata["processWorkingSetBytesAfter"] = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64;
            File.WriteAllText(Path.Combine(output, "metadata.json"), metadata.ToString());
            File.WriteAllText(Path.Combine(output, "ack.json"), new JObject { ["nonce"] = request["nonce"], ["status"] = "DONE", ["sourceSha"] = source, ["framesSha256"] = HashFile(csv), ["metadataSha256"] = HashFile(Path.Combine(output, "metadata.json")) }.ToString()); rows = null;
        }
        static void DisposeCounters() { foreach (var value in counters.Values) value.Dispose(); counters.Clear(); }
        static void Quit() { if (active) Finish("INCONCLUSIVE: Player quit during capture"); var loop = PlayerLoop.GetCurrentPlayerLoop(); Remove(ref loop); PlayerLoop.SetPlayerLoop(loop); Application.quitting -= Quit; }
        static string HashFile(string path) { using (var sha = SHA256.Create()) using (var stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant(); }
    }
}
