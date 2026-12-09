using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEditor;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace ConRoi.Development.Testing
{
    // Opt-in, Editor-only observer. No scene objects, components, refs or poses are authored.
    // One callback at the end of the existing PlayerLoop; removed after capture or Play exit.
    [InitializeOnLoad]
    public static class PerformanceBaselineCapture
    {
        const string Inbox = "LocalPreviewEvidence/PerformanceInbox";
        static readonly HashSet<string> consumed = new HashSet<string>();
        static readonly string[] names = { "Main Thread", "Render Thread", "GPU Frame Time", "Batches Count", "SetPass Calls Count", "GC Allocated In Frame", "Gfx Used Memory" };
        static readonly Dictionary<string, ProfilerRecorder> recorders = new Dictionary<string, ProfilerRecorder>();
        static List<Row> rows;
        static JObject request, metadata;
        static string output;
        static double start, previous, warmup, duration;
        static bool active;
        struct Row
        {
            public int frame, width, height;
            public double elapsed, wall, unity;
            public bool focused, editorActive;
            public long cpu, render, gpu, batches, setPass, gc, gfx, allocated, reserved, mono;
        }
        static PerformanceBaselineCapture()
        {
            EditorApplication.update += Poll;
            EditorApplication.playModeStateChanged += state => { if (active && state == PlayModeStateChange.ExitingPlayMode) Finish("INCONCLUSIVE: Play exited"); };
            AssemblyReloadEvents.beforeAssemblyReload += () => { if (active) Finish("INCONCLUSIVE: assembly reload"); };
        }
        [MenuItem("CON RỐI/Diagnostics/Performance/Show capture protocol")]
        static void Protocol() { Debug.Log("Performance observer: publish one unique nonce request to " + Inbox + ". GUI gameplay route only; never moves/configures camera. Editor-only counters are not Player measurements."); }
        static void Poll()
        {
            if (active || !Directory.Exists(Inbox)) return;
            foreach (string file in Directory.GetFiles(Inbox, "*.command.json"))
            {
                string nonce = Path.GetFileName(file).Replace(".command.json", "");
                if (!consumed.Add(nonce)) continue;
                try
                {
                    request = JObject.Parse(File.ReadAllText(file));
                    if ((string)request["nonce"] != nonce || nonce.Length != 32 || !nonce.All(Uri.IsHexDigit)) throw new InvalidOperationException("Invalid capture nonce");
                    output = Path.GetFullPath(Path.Combine(Inbox, nonce));
                    if (Directory.Exists(output)) continue; // Immutable receipt, including after domain reload.
                    Directory.CreateDirectory(output);
                    if (!EditorApplication.isPlaying || EditorApplication.isCompiling || SceneManager.GetActiveScene().path != "Assets/_Game/Scenes/Investigation.unity" || SceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Require clean Investigation in stable Play Mode");
                    warmup = (double)request["warmupSeconds"]; duration = (double)request["durationSeconds"];
                    if (warmup < 10 || duration < 30 || duration > 180) throw new InvalidOperationException("Require warmup>=10s, duration30..180s");
                    string source = GitHead();
                    if (source != (string)request["sourceSha"]) throw new InvalidOperationException("Source changed before capture");
                    rows = new List<Row>(65536); recorders.Clear();
                    var handles = new List<ProfilerRecorderHandle>(); ProfilerRecorderHandle.GetAvailable(handles);
                    var counters = new JArray();
                    foreach (string name in names)
                    {
                        if (name == "Batches Count")
                        {
                            counters.Add(new JObject { ["name"] = name, ["available"] = true, ["unit"] = "Count", ["source"] = "UnityEditor.UnityStats.drawCalls (rendering draw calls; compare Game View Stats Batches label, not UI Toolkit recorder)" });
                            continue;
                        }
                        var matches = handles.Where(h => ProfilerRecorderHandle.GetDescription(h).Name == name)
                            .Where(h => name != "Batches Count" || ProfilerRecorderHandle.GetDescription(h).Category.Name == "Render").ToArray();
                        if (matches.Length == 0) { counters.Add(new JObject { ["name"] = name, ["available"] = false }); continue; }
                        var description = ProfilerRecorderHandle.GetDescription(matches[0]);
                        var recorder = ProfilerRecorder.StartNew(description.Category, name, 1);
                        recorders[name] = recorder;
                        counters.Add(new JObject { ["name"] = name, ["available"] = recorder.Valid, ["unit"] = description.UnitType.ToString(), ["category"] = description.Category.Name });
                    }
                    var cameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude).Where(c => c.gameObject.scene.IsValid() && c.enabled).ToArray();
                    metadata = new JObject {
                        ["nonce"] = nonce, ["request"] = request.DeepClone(), ["sourceSha"] = source, ["utc"] = DateTime.UtcNow.ToString("O"),
                        ["unity"] = Application.unityVersion, ["scope"] = "Editor Play Mode, instrumented; not standalone Player or uninstrumented baseline",
                        ["scene"] = SceneManager.GetActiveScene().path, ["sceneSha256"] = HashFile(SceneManager.GetActiveScene().path),
                        ["editorAssemblySha256"] = HashFile("Library/ScriptAssemblies/Assembly-CSharp-Editor.dll"), ["runtimeAssemblySha256"] = HashFile("Library/ScriptAssemblies/Assembly-CSharp.dll"),
                        ["width"] = Screen.width, ["height"] = Screen.height, ["qualityIndex"] = QualitySettings.GetQualityLevel(), ["quality"] = QualitySettings.names[QualitySettings.GetQualityLevel()],
                        ["vSyncCount"] = QualitySettings.vSyncCount, ["targetFrameRate"] = Application.targetFrameRate, ["graphicsApi"] = SystemInfo.graphicsDeviceType.ToString(), ["graphicsVersion"] = SystemInfo.graphicsDeviceVersion,
                        ["gpu"] = SystemInfo.graphicsDeviceName, ["gpuCapacityMiB"] = SystemInfo.graphicsMemorySize, ["cpu"] = SystemInfo.processorType, ["cpuThreads"] = SystemInfo.processorCount,
                        ["systemMemoryMiB"] = SystemInfo.systemMemorySize, ["os"] = SystemInfo.operatingSystem,
                        ["counters"] = counters, ["camerasBefore"] = new JArray(cameras.Select(CameraState)),
                        ["frameDefinition"] = "Stopwatch interval between consecutive end-of-PlayerLoop samples. Unity unscaledDeltaTime also saved. Render/profiler counters can refer to preceding frame; aggregate only.",
                        ["memoryDefinition"] = "allocated/reserved/mono = Unity Profiler bytes for entire Editor process, not Player RSS. Gfx Used Memory = Unity graphics allocation counter, not physical VRAM residency; gpuCapacityMiB is device capacity, not usage.",
                        ["cpuDefinition"] = "Main Thread recorder nanoseconds inclusive frame marker, potentially includes waiting/Editor overhead. Not CPU busy time; GPU counter unavailable/nonpositive is missing, not zero GPU workload.",
                        ["observer"] = "One preallocated row per frame; no per-frame CSV serialization. CSV/hash/ack written only after capture. Existing scene/cameras/settings untouched."
                    };
                    File.WriteAllText(Path.Combine(output, "metadata.json"), metadata.ToString());
                    start = Now; previous = 0; active = true;
                    var loop = PlayerLoop.GetCurrentPlayerLoop();
                    if (!Insert(ref loop)) throw new InvalidOperationException("PostLateUpdate not found");
                    PlayerLoop.SetPlayerLoop(loop);
                }
                catch (Exception ex)
                {
                    active = false; DisposeRecorders();
                    if (!string.IsNullOrEmpty(output) && Directory.Exists(output)) File.WriteAllText(Path.Combine(output, "error.json"), new JObject { ["status"] = "FAIL", ["error"] = ex.ToString() }.ToString());
                    Debug.LogException(ex);
                }
                break;
            }
        }
        static bool Insert(ref PlayerLoopSystem loop)
        {
            if (loop.type == typeof(UnityEngine.PlayerLoop.PostLateUpdate))
            {
                var parts = loop.subSystemList.ToList(); parts.Add(new PlayerLoopSystem { type = typeof(PerformanceBaselineCapture), updateDelegate = Sample }); loop.subSystemList = parts.ToArray(); return true;
            }
            if (loop.subSystemList != null) for (int i = 0; i < loop.subSystemList.Length; i++) if (Insert(ref loop.subSystemList[i])) return true;
            return false;
        }
        static void Remove(ref PlayerLoopSystem loop)
        {
            if (loop.subSystemList == null) return;
            loop.subSystemList = loop.subSystemList.Where(x => x.type != typeof(PerformanceBaselineCapture)).ToArray();
            for (int i = 0; i < loop.subSystemList.Length; i++) Remove(ref loop.subSystemList[i]);
        }
        static double Now => (double)System.Diagnostics.Stopwatch.GetTimestamp() / System.Diagnostics.Stopwatch.Frequency;
        static long Counter(string name) => recorders.TryGetValue(name, out var recorder) && recorder.Valid ? recorder.LastValue : -1;
        static JObject CameraState(Camera c) => new JObject { ["name"] = c.name, ["position"] = c.transform.position.ToString("F5"), ["rotation"] = c.transform.rotation.ToString("F5"), ["fieldOfView"] = c.fieldOfView, ["pixelWidth"] = c.pixelWidth, ["pixelHeight"] = c.pixelHeight };
        static void Sample()
        {
            if (!active) return;
            double now = Now, elapsed = now - start;
            if (elapsed < warmup) { previous = now; return; }
            if (elapsed >= warmup + duration) { Finish("CAPTURED; coverage/foreground/statistical validation required"); return; }
            if (previous > 0) rows.Add(new Row { frame = Time.frameCount, elapsed = elapsed - warmup, wall = (now - previous) * 1000, unity = Time.unscaledDeltaTime * 1000,
                width = Screen.width, height = Screen.height, focused = Application.isFocused, editorActive = UnityEditorInternal.InternalEditorUtility.isApplicationActive,
                cpu = Counter(names[0]), render = Counter(names[1]), gpu = Counter(names[2]), batches = UnityEditor.UnityStats.drawCalls, setPass = Counter(names[4]), gc = Counter(names[5]), gfx = Counter(names[6]),
                allocated = Profiler.GetTotalAllocatedMemoryLong(), reserved = Profiler.GetTotalReservedMemoryLong(), mono = Profiler.GetMonoUsedSizeLong() });
            previous = now;
        }
        static void Finish(string status)
        {
            if (!active) return;
            active = false;
            var loop = PlayerLoop.GetCurrentPlayerLoop(); Remove(ref loop); PlayerLoop.SetPlayerLoop(loop);
            DisposeRecorders();
            string csv = Path.Combine(output, "frames.csv");
            using (var writer = new StreamWriter(csv))
            {
                writer.WriteLine("frame,elapsed_s,wall_ms,unity_ms,width,height,focused,editor_active,cpu_ns,render_ns,gpu_ns,batches,setpass,gc_bytes,gfx_bytes,allocated_bytes,reserved_bytes,mono_bytes");
                foreach (var v in rows) writer.WriteLine(string.Join(",", v.frame, v.elapsed.ToString("F8", CultureInfo.InvariantCulture), v.wall.ToString("F8", CultureInfo.InvariantCulture), v.unity.ToString("F8", CultureInfo.InvariantCulture), v.width, v.height, v.focused ? 1 : 0, v.editorActive ? 1 : 0, v.cpu, v.render, v.gpu, v.batches, v.setPass, v.gc, v.gfx, v.allocated, v.reserved, v.mono));
            }
            metadata["status"] = status; metadata["frameCount"] = rows.Count; metadata["endedUtc"] = DateTime.UtcNow.ToString("O");
            File.WriteAllText(Path.Combine(output, "metadata.json"), metadata.ToString());
            File.WriteAllText(Path.Combine(output, "ack.json"), new JObject { ["nonce"] = request["nonce"], ["status"] = "DONE", ["sourceSha"] = request["sourceSha"], ["framesSha256"] = HashFile(csv), ["metadataSha256"] = HashFile(Path.Combine(output, "metadata.json")) }.ToString());
            rows = null;
        }
        static void DisposeRecorders() { foreach (var recorder in recorders.Values) recorder.Dispose(); recorders.Clear(); }
        static string HashFile(string path) { using (var sha = SHA256.Create()) using (var stream = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant(); }
        static string GitHead()
        {
            var info = new System.Diagnostics.ProcessStartInfo("git", "rev-parse HEAD") { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true };
            using (var process = System.Diagnostics.Process.Start(info)) { string value = process.StandardOutput.ReadToEnd().Trim(); process.WaitForExit(); if (process.ExitCode != 0) throw new InvalidOperationException("Cannot read source SHA"); return value; }
        }
    }
}
