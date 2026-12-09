using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using ConRoi.Gameplay.EditorChecks;

namespace ConRoi.Development.Testing
{
    // Read-only registry contract. Never invokes the legacy authoring/profile tools.
    public static class EditorMenuContractChecks
    {
        [MenuItem(InvestigationEditorMenus.MenuContract)]
        static void Run()
        {
            if (Application.isPlaying || EditorApplication.isCompiling)
                throw new InvalidOperationException("Run menu contract in idle Edit Mode.");
            var expected = new Dictionary<string, string> {
                { InvestigationEditorMenus.Baseline, "ConRoi.Development.Testing.ProductionBaselineChecks.Run" },
                { InvestigationEditorMenus.WindowsBuild, "ConRoi.Development.Testing.WindowsPlayerBuildCheck.Run" },
                { InvestigationEditorMenus.RamTests, "ConRoi.Tests.InvestigationRam.Editor.RamRun.RunRequested" },
                { InvestigationEditorMenus.Sandbox, "ConRoi.Gameplay.EditorChecks.FullCaseSandboxWindow.Open" },
                { InvestigationEditorMenus.LegacyPlay, "ConRoi.Gameplay.EditorChecks.FullCasePlayLauncher.Open" },
                { InvestigationEditorMenus.LegacyPrepare, "C3LiveEditorBridge.PrepareManual" },
                { InvestigationEditorMenus.LegacyInspect, "C3LiveEditorBridge.Inspect" },
                { InvestigationEditorMenus.Sweep, "ConRoi.Investigation.MechanismConfigurationSweep.Run" },
                { InvestigationEditorMenus.RamOriginal, "ConRoi.Investigation.InvestigationRamDiagnostics.Original" },
                { InvestigationEditorMenus.RamCorrected, "ConRoi.Investigation.InvestigationRamDiagnostics.Corrected" },
                { InvestigationEditorMenus.WorkshopCapture, "ConRoi.PreviewLocal.PreviewLocalWorkshopVisualChecks.CaptureSet" },
                { InvestigationEditorMenus.WorkshopFps, "ConRoi.PreviewLocal.PreviewLocalWorkshopVisualChecks.MeasureFps" },
                { InvestigationEditorMenus.LegacyAssembly, "ConRoiSceneAssembly.Assemble" },
                { InvestigationEditorMenus.MenuContract, "ConRoi.Development.Testing.EditorMenuContractChecks.Run" }
            };
            var registered = TypeCache.GetMethodsWithAttribute<MenuItem>()
                .SelectMany(method => method.GetCustomAttributes(typeof(MenuItem), false).Cast<MenuItem>()
                    .Where(attribute => !attribute.validate)
                    .Select(attribute => new { Method = method, Path = attribute.menuItem })).ToArray();
            var rows = new JArray();
            foreach (var pair in expected)
            {
                var matches = registered.Where(item => item.Path == pair.Key).ToArray();
                bool pass = matches.Length == 1 && matches[0].Method.IsStatic &&
                    matches[0].Method.ReturnType == typeof(void) && matches[0].Method.GetParameters().Length == 0 &&
                    matches[0].Method.DeclaringType.FullName + "." + matches[0].Method.Name == pair.Value &&
                    matches[0].Method.DeclaringType.Assembly.GetName().Name.EndsWith("Editor", StringComparison.Ordinal);
                rows.Add(new JObject { ["path"] = pair.Key, ["method"] = pair.Value, ["pass"] = pass });
            }
            string[] retired = { "Con Roi/", "CON ROI/", "C3 v30/", "Tools/CON ROI/", "CON RỐI/Preview Local/" };
            var leftovers = registered.Where(item => retired.Any(root => item.Path.StartsWith(root, StringComparison.Ordinal)))
                .Select(item => item.Path).ToArray();
            bool helpPass = FullCasePlayLaunchHelp.Instructions.Contains(InvestigationEditorMenus.LegacyPlay);
            bool success = rows.All(row => (bool)row["pass"]) && leftovers.Length == 0 && helpPass;
            string output = "LocalPreviewEvidence/EditorMenuContract/" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(output);
            File.WriteAllText(output + "/results.json", new JObject {
                ["status"] = success ? "PASS" : "FAIL", ["unity"] = Application.unityVersion,
                ["utc"] = DateTime.UtcNow.ToString("O"), ["checks"] = rows,
                ["retiredRootRegistrations"] = JArray.FromObject(leftovers),
                ["helpTargetsRegisteredMenu"] = helpPass,
                ["scope"] = "Compiled Editor registrations, target signatures and assembly boundary; no tool execution, scene authoring or profile IO"
            }.ToString());
            if (!success) throw new InvalidOperationException("Editor menu contract FAIL: " + output);
            Debug.Log("Editor menu contract PASS " + rows.Count + ": " + output);
        }
    }
}
