using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json.Linq;
using ConRoi.Core;
using ConRoi.Investigation;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.Tests.Editor
{
    // Private runtime/catalog fixtures and read-only scene checks. No authored object creation,
    // reference assignment, live source grants, profile writes or test-input hooks.
    public static class SceneTransitionContractChecks
    {
        static string Hash(string path)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
        }
        static FullCaseCatalog Copy(FullCaseCatalog catalog) => JsonUtility.FromJson<FullCaseCatalog>(JsonUtility.ToJson(catalog));
        static string WithoutLocation(FullInvestigationRuntime runtime)
        {
            var state = JObject.Parse(runtime.ExportStateJson()); state.Remove("location"); return state.ToString();
        }
        [MenuItem("CON RỐI/Validation/Check Scene transition contract")]
        static void Run()
        {
            string output = "LocalPreviewEvidence/SceneTransitionContract/" + Guid.NewGuid().ToString("N"); Directory.CreateDirectory(output);
            var checks = new JArray();
            Action<string, bool> check = (id, pass) => {
                checks.Add(new JObject { ["id"] = id, ["pass"] = pass });
                if (!pass) throw new InvalidOperationException(id);
            };
            var result = new JObject { ["status"] = "FAIL", ["utc"] = DateTime.UtcNow.ToString("O"),
                ["scope"] = "Private scene-transition/runtime/catalog fixtures and read-only live bindings; not native gameplay or manual provenance acceptance.",
                ["playing"] = Application.isPlaying, ["unity"] = Application.unityVersion,
                ["compiledRuntimeSha256"] = Hash("Library/ScriptAssemblies/Assembly-CSharp.dll"),
                ["compiledEditorSha256"] = Hash("Library/ScriptAssemblies/Assembly-CSharp-Editor.dll") };
            try
            {
                var cfg = UnityEngine.Object.FindObjectsByType<GameplayConfiguration>(FindObjectsInactive.Include)
                    .Single(c => c.gameObject.scene.IsValid() && c.Data);
                check("authored_configuration_complete", cfg.RuntimeConfigured && cfg.Host.IsConfigured);
                check("all_catalog_destinations_bound_once", cfg.LocationIds.Length == cfg.Data.Catalog.locations.Length &&
                    cfg.LocationIds.Distinct().Count() == cfg.LocationIds.Length);
                result["scene"] = cfg.gameObject.scene.path;
                result["spawnBindings"] = new JArray(cfg.LocationIds.Select((id, i) => new JObject {
                    ["id"] = id, ["zone"] = cfg.Zones[i].name, ["spawn"] = cfg.Spawns[i].name,
                    ["position"] = cfg.Spawns[i].position.ToString("R") }));
                var runtime = new FullInvestigationRuntime(cfg.Data.Catalog);
                object context = runtime.DataContext; string before = runtime.ExportStateJson();
                check("null_session_denied", !SceneTransitionContract.Check(null, "workshop", true).Success);
                check("unknown_destination_denied", !SceneTransitionContract.TryTransition(runtime, "missing", true).Success);
                check("missing_binding_denied", !SceneTransitionContract.TryTransition(runtime, "workshop", false).Success);
                check("refusals_preserve_state", before == runtime.ExportStateJson());
                int events = 0; runtime.Changed += () => events++;
                check("same_location_noop", SceneTransitionContract.TryTransition(runtime, runtime.Location, true).Success && events == 0 && runtime.ExportStateJson() == before);
                check("locked_route_not_granted", !SceneTransitionContract.TryTransition(runtime, "homestay", true).Success && runtime.GetHeardStatements().Length == 0);
                runtime.SetPaused(true); before = runtime.ExportStateJson();
                check("world_travel_paused_denied", !SceneTransitionContract.TryTransition(runtime, "workshop", true).Success && runtime.Paused);
                check("refused_menu_remains_paused", !SceneTransitionContract.TryTransition(runtime, "homestay", true, true).Success && runtime.Paused && before == runtime.ExportStateJson());
                check("valid_menu_resumes_and_travels", SceneTransitionContract.TryTransition(runtime, "workshop", true, true).Success && !runtime.Paused && runtime.Location == "workshop");
                check("stale_menu_context_denied", !SceneTransitionContract.TryTransition(runtime, "office", true, true).Success && runtime.Location == "workshop");
                runtime.SetModal(FullCaseModal.Inspect);
                check("modal_travel_denied", !SceneTransitionContract.TryTransition(runtime, "office", true).Success && runtime.Modal == FullCaseModal.Inspect);
                runtime.Cancel();
                check("collect_and_view_do_not_record", runtime.TryCollect("r03").Success && runtime.TryInspect("r03").Success && runtime.GetRecords().Single(r => r.id == "r03").observations.Count == 0);
                check("explicit_observation_record", runtime.TryRecordObservation("r03", 0).Success); runtime.Cancel();
                var owner = new InvestigationSessionState(); check("private_sync_once", ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 1);
                owner.Current.dossier.Note("GT-01", "r03.obs.0", "phù hợp"); owner.Current.dossier.claims[0].grounds.Add("r03.obs.0");
                var session = owner.Current; int generation = owner.Generation; string canonical = InvestigationSerializer.Encode(session), sourceState = WithoutLocation(runtime);
                check("travel_keeps_source_context", SceneTransitionContract.TryTransition(runtime, "office", true).Success && ReferenceEquals(context, runtime.DataContext));
                check("reentry_keeps_viewed_records", SceneTransitionContract.TryTransition(runtime, "workshop", true).Success && runtime.GetRecords().Single(r => r.id == "r03").viewed && WithoutLocation(runtime) == sourceState);
                check("travel_does_not_replace_canonical_owner", ReferenceEquals(session, owner.Current) && generation == owner.Generation && InvestigationSerializer.Encode(owner.Current) == canonical);
                check("repeat_sync_no_duplicate", ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 0 && owner.Current.dossier.observations.Count == 1);
                // Test the existing Inspected/Permission predicates in a detached catalog, never the asset/live session.
                var viewedCatalog = Copy(cfg.Data.Catalog); viewedCatalog.locations.Single(l => l.id == "market").requires = new[] { new FullRequirement(FullRequirementKind.Inspected, "r03") };
                var viewed = new FullInvestigationRuntime(viewedCatalog);
                check("viewed_source_location", SceneTransitionContract.TryTransition(viewed, "workshop", true).Success);
                check("viewed_gate_before_collect_denied", !SceneTransitionContract.TryTransition(viewed, "market", true).Success);
                check("collected_is_not_viewed", viewed.TryCollect("r03").Success && !SceneTransitionContract.Check(viewed, "market", true).Success);
                check("explicit_view_satisfies_gate", viewed.TryInspect("r03").Success); viewed.Cancel();
                check("viewed_gate_travel_allowed", SceneTransitionContract.TryTransition(viewed, "market", true).Success);
                var accessCatalog = Copy(cfg.Data.Catalog); accessCatalog.locations.Single(l => l.id == "workshop").requires = new[] { new FullRequirement(FullRequirementKind.Permission, "test.samples") };
                accessCatalog.permissions.Single(p => p.id == "test.samples").requires = new FullRequirement[0];
                var access = new FullInvestigationRuntime(accessCatalog);
                check("permission_not_implicitly_awarded", !SceneTransitionContract.TryTransition(access, "workshop", true).Success && !access.HasPermission("test.samples"));
                access.SetModal(FullCaseModal.Conversation); check("explicit_permission_request", access.TryRequestAccess("test.samples").Success); access.Cancel();
                check("permission_allows_transition", SceneTransitionContract.TryTransition(access, "workshop", true).Success && access.HasPermission("test.samples"));
                if (Application.isPlaying)
                {
                    var host = cfg.Host; var binding = cfg.InvestigationBinding;
                    var liveContext = host.Runtime.DataContext; var liveSession = binding.Session; int liveGeneration = binding.SessionGeneration;
                    var pose = host.Movement.transform.position; string liveState = host.Runtime.ExportStateJson();
                    check("live_all_destinations_bound", cfg.LocationIds.All(host.HasTransitionDestination));
                    check("live_unknown_transition_readonly", !host.CanTransition("missing"));
                    check("live_reader_does_not_mutate", ReferenceEquals(liveContext, host.Runtime.DataContext) && ReferenceEquals(liveSession, binding.Session) && liveGeneration == binding.SessionGeneration && pose == host.Movement.transform.position && liveState == host.Runtime.ExportStateJson());
                }
                result["status"] = "PASS";
            }
            catch (Exception error) { result["error"] = error.ToString(); }
            result["checks"] = checks;
            File.WriteAllText(output + "/result.json", result.ToString());
            File.WriteAllText(output + "/ack.json", new JObject { ["status"] = result["status"], ["resultSha256"] = Hash(output + "/result.json") }.ToString());
            if ((string)result["status"] != "PASS") throw new InvalidOperationException("Scene transition contract FAIL; preserve receipt: " + output);
            Debug.Log("Scene transition contract PASS: " + output);
        }
    }
}
