// PREVIEW LOCAL capture/FPS exception. No scene authoring, gameplay input, or save IO.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ConRoi.PreviewLocal
{
    [InitializeOnLoad]
    public static class PreviewLocalWorkshopVisualChecks
    {
        const string ConfigPath = "LocalPreviewEvidence/B1_20261122/workshop-shots.json";
        const string ScenePath = "Assets/_Game/Scenes/Investigation.unity";
        const string Pending = "PreviewLocal.WorkshopVisualChecks.Request";
        static JObject config;
        static JArray results;
        static Camera temporary;
        static Camera player;
        static bool playerEnabled;
        static Vector3 playerPosition;
        static Quaternion playerRotation;
        static float playerFov;
        static string originalCameraJson;
        static string sceneHash;
        static string output;
        static string request;
        static string configHash;
        static JObject shot;
        static int index, frame, phase, repeat;
        static double next, sampleStart;
        static List<float> frames;
        static List<int> draws;
        static int lastFrame = -1;
        static int framesToSkip;
        static JObject measurement;

        static PreviewLocalWorkshopVisualChecks()
        {
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += state => {
                if (state == PlayModeStateChange.ExitingPlayMode && config != null)
                    Finish("INCONCLUSIVE: Play ended before capture completed");
            };
            AssemblyReloadEvents.beforeAssemblyReload += () => {
                if (config != null) Finish("INCONCLUSIVE: domain reload");
            };
        }

        [MenuItem(ConRoi.Gameplay.EditorChecks.InvestigationEditorMenus.WorkshopCapture)]
        public static void CaptureSet() { Queue("capture"); }
        [MenuItem(ConRoi.Gameplay.EditorChecks.InvestigationEditorMenus.WorkshopFps)]
        public static void MeasureFps() { Queue("fps"); }
        // Retained API shell for historical callers; no active A1/clip gate.
        public static void CaptureLiveClip() { Debug.Log("NOT RUN: A1/clip retired by GDD v3.7; historical evidence retained."); }

        static void Queue(string kind)
        {
            if (config != null) throw new InvalidOperationException("Capture already active");
            SessionState.SetString(Pending, kind);
        }

        // Mailbox is a check-only request; supports automation without altering any existing bridge.
        static void Tick()
        {
            try
            {
                if (config == null)
                {
                    var message = "LocalPreviewEvidence/B1_20261122/capture-request.json";
                    if (File.Exists(message))
                    {
                        var req = JObject.Parse(File.ReadAllText(message));
                        string nonce = (string)req["nonce"];
                        if (!string.IsNullOrEmpty(nonce) &&
                            SessionState.GetString(Pending + ".nonce", "") != nonce)
                        {
                            SessionState.SetString(Pending + ".nonce", nonce);
                            SessionState.SetString(Pending, (string)req["kind"]);
                        }
                    }
                    string kind = SessionState.GetString(Pending, "");
                    if (string.IsNullOrEmpty(kind)) return;
                    SessionState.SetString(Pending, "");
                    Begin(kind);
                    return;
                }
                if (!EditorApplication.isPlaying || EditorApplication.isCompiling)
                {
                    Finish("INCONCLUSIVE: capture requires active Play with no compilation"); return;
                }
                if (EditorApplication.timeSinceStartup < next) return;
                if (request == "fps") { FpsTick(); return; }
                if (phase == 0)
                {
                    var shots = (JArray)config["shots"];
                    if (index >= shots.Count) { Finish("Capture set completed"); return; }
                    shot = (JObject)shots[index++];
                    if (!PrepareCamera(shot)) { results.Add(NotRun(shot, "Anchor inactive or absent")); return; }
                    next = EditorApplication.timeSinceStartup + (double)config["settleSeconds"];
                    phase = 1;
                    frame = Time.frameCount;
                }
                else if (Time.frameCount >= frame + 3)
                {
                    ScreenCapture.CaptureScreenshot(Path.Combine(output, (string)shot["name"] + ".png"));
                    results.Add(CameraMetadata(shot));
                    next = EditorApplication.timeSinceStartup + .15;
                    phase = 0;
                }
            }
            catch (Exception ex)
            {
                if (results != null) results.Add(new JObject {
                    ["status"] = "FAIL", ["exception"] = ex.ToString()
                });
                Finish("FAIL: capture tool exception");
                Debug.LogException(ex);
            }
        }

        static void Begin(string kind)
        {
            if (kind == "clip") { CaptureLiveClip(); return; }
            if (kind != "capture" && kind != "fps")
                throw new ArgumentException("Unknown capture-only command: " + kind);
            var scene = SceneManager.GetActiveScene();
            if (!EditorApplication.isPlaying || scene.path != ScenePath || scene.isDirty)
                throw new InvalidOperationException("Open clean PREVIEW LOCAL scene and enter Play first");
            var cfg = UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();
            if (!cfg || !cfg.PlayerCamera) throw new InvalidOperationException("Missing configured player camera");
            config = JObject.Parse(File.ReadAllText(ConfigPath));
            if ((int)config["width"] != Screen.width || (int)config["height"] != Screen.height)
            {
                config = null;
                throw new InvalidOperationException("Game View must match configured 1920x1080; tool does not change resolution");
            }
            request = kind;
            output = Path.Combine("LocalPreviewEvidence/B1_20261122",
                kind + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(output);
            results = new JArray();
            sceneHash = Hash(ScenePath);
            configHash = Hash(ConfigPath);
            player = cfg.PlayerCamera;
            playerEnabled = player.enabled;
            playerPosition = player.transform.position;
            playerRotation = player.transform.rotation;
            playerFov = player.fieldOfView;
            originalCameraJson = EditorJsonUtility.ToJson(player);
            phase = index = repeat = 0;
            next = EditorApplication.timeSinceStartup;
            var go = new GameObject("B1_CAPTURE_ONLY_TEMPORARY_CAMERA");
            go.hideFlags = HideFlags.HideAndDontSave;
            temporary = go.AddComponent<Camera>();
            temporary.CopyFrom(player);
            temporary.targetTexture = null;
            temporary.depth = player.depth + 1;
            temporary.enabled = true;
            var src = player.GetComponent<UniversalAdditionalCameraData>();
            var dst = temporary.gameObject.AddComponent<UniversalAdditionalCameraData>();
            if (src)
            {
                dst.renderPostProcessing = src.renderPostProcessing;
                dst.renderShadows = src.renderShadows;
                dst.volumeLayerMask = src.volumeLayerMask;
                dst.antialiasing = src.antialiasing;
                dst.antialiasingQuality = src.antialiasingQuality;
            }
            // Only the original camera enabled flag changes temporarily; restored exactly.
            player.enabled = false;
        }

        static Transform Find(string path)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == path) return root.transform;
                if (path.StartsWith(root.name + "/", StringComparison.Ordinal))
                {
                    var result = root.transform.Find(path.Substring(root.name.Length + 1));
                    if (result) return result;
                }
            }
            return null;
        }
        static Vector3 V(JToken token)
        {
            return new Vector3((float)token[0], (float)token[1], (float)token[2]);
        }
        static bool PrepareCamera(JObject view)
        {
            Transform anchor = null;
            if (!string.IsNullOrEmpty((string)view["anchor"]))
            {
                anchor = Find((string)view["anchor"]);
                if (!anchor || !anchor.gameObject.activeInHierarchy) return false;
            }
            Vector3 at = V(view["position"]), target = V(view["lookAt"]);
            if (anchor) { at = anchor.TransformPoint(at); target = anchor.TransformPoint(target); }
            temporary.transform.SetPositionAndRotation(at, Quaternion.LookRotation(target - at, Vector3.up));
            temporary.fieldOfView = (float)view["fov"];
            return true;
        }
        static JArray Vec(Vector3 v) { return new JArray(v.x, v.y, v.z); }
        static JArray Quat(Quaternion q) { return new JArray(q.x, q.y, q.z, q.w); }
        static JObject NotRun(JObject view, string reason)
        {
            return new JObject { ["name"] = (string)view["name"],
                ["status"] = "NOT RUN", ["reason"] = reason, ["configuration"] = view.DeepClone() };
        }
        static JObject CameraMetadata(JObject view)
        {
            return new JObject {
                ["name"] = (string)view["name"], ["status"] = "CAPTURED - visual review required",
                ["configuration"] = view.DeepClone(),
                ["position"] = Vec(temporary.transform.position),
                ["rotationEuler"] = Vec(temporary.transform.eulerAngles),
                ["rotationQuaternion"] = Quat(temporary.transform.rotation),
                ["fov"] = temporary.fieldOfView, ["cullingMask"] = temporary.cullingMask,
                ["width"] = Screen.width, ["height"] = Screen.height,
                ["frame"] = Time.frameCount, ["camera"] = "temporary CopyFrom configured player camera",
                ["gameplayUnchangedByTool"] = true
            };
        }

        static void FpsTick()
        {
            if (phase == 0)
            {
                shot = (JObject)config["fpsView"];
                if (!PrepareCamera(shot))
                { results.Add(NotRun(shot, "FPS anchor inactive or absent")); Finish("NOT RUN"); return; }
                if (repeat >= (int)config["fpsRepeats"]) { Finish("FPS measurements completed"); return; }
                frames = new List<float>(); draws = new List<int>();
                measurement = CameraMetadata(shot);
                measurement["repeat"] = repeat++;
                measurement["status"] = "MEASURED - GUI Editor, not build";
                measurement["cpuModel"] = SystemInfo.processorType;
                measurement["cpuThreads"] = SystemInfo.processorCount;
                measurement["gpu"] = SystemInfo.graphicsDeviceName;
                measurement["gpuMemoryMB"] = SystemInfo.graphicsMemorySize;
                measurement["systemMemoryMB"] = SystemInfo.systemMemorySize;
                measurement["cpuTiming"] = "NOT RUN";
                measurement["gpuTiming"] = "NOT RUN";
                measurement["textureMemory"] = "NOT RUN";
                measurement["note"] = "Temporary camera replaces player output; overlay UI/runtime remains as-is. No synthetic input or progress injection.";
                next = EditorApplication.timeSinceStartup + (double)config["warmupSeconds"];
                phase = 1;
                return;
            }
            if (phase == 1)
            {
                sampleStart = EditorApplication.timeSinceStartup;
                lastFrame = Time.frameCount; framesToSkip = 0;
                phase = 2; return;
            }
            if (Time.frameCount != lastFrame)
            {
                int elapsedFrames = Time.frameCount - lastFrame;
                if (elapsedFrames == 1)
                {
                    frames.Add(Time.unscaledDeltaTime * 1000);
                    draws.Add(UnityStats.drawCalls);
                }
                else framesToSkip += elapsedFrames;
                lastFrame = Time.frameCount;
            }
            if (EditorApplication.timeSinceStartup - sampleStart < (double)config["fpsSeconds"]) return;
            double duration = EditorApplication.timeSinceStartup - sampleStart;
            measurement["sampleDurationWallSeconds"] = duration;
            measurement["samples"] = frames.Count;
            measurement["missedFrames"] = framesToSkip;
            measurement["frameMsRaw"] = new JArray(frames);
            measurement["drawCallsRaw"] = new JArray(draws);
            measurement["allocatedMemoryBytes"] = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
            measurement["monoUsedBytes"] = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
            measurement["fpsFromSampledFrameTimes"] = frames.Count > 0 ? 1000.0 / frames.Average() : 0;
            measurement["status"] = frames.Count > 0 ? "MEASURED - visual/performance review required" : "NOT RUN";
            results.Add(measurement);
            phase = 0;
        }

        static string Hash(string path)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
        }
        static void Finish(string reason)
        {
            if (config == null) return;
            bool cameraRestored = true;
            if (temporary) UnityEngine.Object.DestroyImmediate(temporary.gameObject);
            temporary = null;
            if (player)
            {
                player.enabled = playerEnabled;
                cameraRestored = EditorJsonUtility.ToJson(player) == originalCameraJson &&
                    player.transform.position == playerPosition &&
                    player.transform.rotation == playerRotation && player.fieldOfView == playerFov;
                // No repair of other objects or transforms; mismatch is reported, never overwritten.
            }
            string afterHash = Hash(ScenePath);
            if (!string.IsNullOrEmpty(output))
                File.WriteAllText(Path.Combine(output, "results.json"), new JObject {
                    ["reason"] = reason, ["scene"] = ScenePath,
                    ["sceneHashBefore"] = sceneHash, ["sceneHashAfter"] = afterHash,
                    ["sceneHashUnchanged"] = sceneHash == afterHash,
                    ["sourceCameraRestoredExactly"] = cameraRestored,
                    ["cameraTransformChangedByLiveController"] = !cameraRestored,
                    ["configurationHash"] = configHash,
                    ["shaderPipeline"] = "current pipeline unchanged",
                    ["configuration"] = config.DeepClone(), ["results"] = results,
                    ["limitations"] = "Only capture/FPS. No gameplay/Save/Load, actor pose or real-object transforms/layers/colliders changed by tool. GUI Editor measurements only."
                }.ToString());
            config = null; player = null; results = null;
            Debug.Log("B1 capture-only check finished: " + reason + " -> " + output);
        }
    }
}
