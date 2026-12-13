using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json.Linq;
using ConRoi.Core;

namespace ConRoi.Tests.Editor
{
    // Read-only Inspector/input diagnostics. Never configures a scene or grants evidence.
    public static class PlayerInputContractChecks
    {
        static string Hash(string path)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
        }
        [MenuItem("CON RỐI/Validation/Check Player input contract")]
        static void Run()
        {
            var hosts = UnityEngine.Object.FindObjectsByType<GameplaySessionHost>(FindObjectsInactive.Include)
                .Where(h => h.gameObject.scene.IsValid()).ToArray();
            if (hosts.Length != 1) throw new InvalidOperationException("Open Investigation with exactly one authored gameplay host.");
            var host = hosts[0]; var cfg = host.GetComponent<GameplayConfiguration>(); var checks = new JArray();
            Action<string, bool> check = (id, pass) => checks.Add(new JObject { ["id"] = id, ["pass"] = pass });
            check("movement_reference_identity", host.Movement && host.Movement.IsConfigured);
            check("look_reference_identity", host.Look && host.Eye && host.Look.IsConfiguredFor(host.Movement, host.Eye.transform));
            check("wrong_player_rejected", host.Look && host.Eye && !host.Look.IsConfiguredFor(null, host.Eye.transform));
            check("missing_eye_rejected", host.Look && !host.Look.IsConfiguredFor(host.Movement, null));
            check("wrong_eye_rejected", host.Look && host.Movement && !host.Look.IsConfiguredFor(host.Movement, host.Movement.transform));
            check("host_configuration", host.IsConfigured);
            check("composition_camera_identity", cfg && cfg.PlayerCamera == host.Eye && cfg.RuntimeConfigured);
            check("legacy_input_fixture_off", host.Movement && !host.Movement.enableAutomatedTestInput && !host.Movement.TestInputHookActive);
            check("target_key_uniqueness", cfg && cfg.Targets != null && cfg.Targets.Length > 0 &&
                cfg.Targets.All(t => t && !string.IsNullOrWhiteSpace(t.Key) && !string.IsNullOrWhiteSpace(t.StableId) && !string.IsNullOrWhiteSpace(t.LocationId)) &&
                cfg.Targets.Select(t => t.Key).Distinct().Count() == cfg.Targets.Length);
            var state = new JObject { ["playing"] = Application.isPlaying, ["focused"] = Application.isFocused,
                ["hostActive"] = host.isActiveAndEnabled, ["initialized"] = host.IsInitialized, ["configured"] = host.IsConfigured,
                ["worldInput"] = host.WorldInputAvailable, ["movementEnabled"] = host.Movement && host.Movement.enabled,
                ["actionsEnabled"] = host.Movement && host.Movement.GameplayActionsEnabled,
                ["lookEnabled"] = host.Look && host.Look.enabled, ["cursorLocked"] = Cursor.lockState == CursorLockMode.Locked,
                ["cursorVisible"] = Cursor.visible, ["eyePosition"] = host.Eye ? host.Eye.transform.position.ToString("R") : "" };
            if (Application.isPlaying && host.IsInitialized)
            {
                check("unavailable_context_not_world", host.isActiveAndEnabled && Application.isFocused && !host.IsPaused &&
                    host.ActiveModal == ConRoi.Investigation.V36.R107.FullCaseModal.None || !host.WorldInputAvailable);
                check("controls_follow_owner", host.Movement.enabled == host.WorldInputAvailable &&
                    host.Look.enabled == host.WorldInputAvailable && host.Movement.GameplayActionsEnabled == host.WorldInputAvailable);
                // Selecting an Editor menu can release the OS cursor; cursor state is captured, not asserted here.
            }
            bool passAll = checks.All(c => (bool)c["pass"]);
            string output = "LocalPreviewEvidence/PlayerInputContract/" + Guid.NewGuid().ToString("N"); Directory.CreateDirectory(output);
            var result = new JObject { ["status"] = passAll ? "PASS" : "FAIL", ["utc"] = DateTime.UtcNow.ToString("O"),
                ["unity"] = Application.unityVersion, ["scene"] = host.gameObject.scene.path,
                ["scope"] = "Read-only authored references/input state; not native gameplay or hardware gamepad acceptance",
                ["compiledRuntimeSha256"] = Hash("Library/ScriptAssemblies/Assembly-CSharp.dll"),
                ["compiledEditorSha256"] = Hash("Library/ScriptAssemblies/Assembly-CSharp-Editor.dll"),
                ["checks"] = checks, ["state"] = state };
            File.WriteAllText(output + "/result.json", result.ToString());
            File.WriteAllText(output + "/ack.json", new JObject { ["status"] = result["status"], ["resultSha256"] = Hash(output + "/result.json") }.ToString());
            if (!passAll) throw new InvalidOperationException("Player input contract FAIL; preserve receipt: " + output);
            Debug.Log("Player input contract PASS: " + output);
        }
    }
}
