using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json.Linq;
using ConRoi.Investigation;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.Tests.Editor
{
    // Isolated DTO/runtime-library tests plus optional live adapter API checks.
    // Never creates/configures GameObjects, injects live observations, or writes profiles.
    public static class SessionRegistryContractChecks
    {
        static string Hash(string path)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
        }
        [MenuItem("CON RỐI/Validation/Check Session registry contract")]
        static void Run()
        {
            string output = "LocalPreviewEvidence/SessionRegistryContract/" + Guid.NewGuid().ToString("N"); Directory.CreateDirectory(output);
            var checks = new JArray();
            Action<string, bool> check = (id, pass) => {
                checks.Add(new JObject { ["id"] = id, ["pass"] = pass });
                if (!pass) throw new InvalidOperationException(id);
            };
            var result = new JObject { ["status"] = "FAIL", ["utc"] = DateTime.UtcNow.ToString("O"),
                ["scope"] = "Isolated session/selected-source API fixtures; live adapter lifecycle API when in Play. Not natural gameplay acceptance.",
                ["playing"] = Application.isPlaying, ["unity"] = Application.unityVersion,
                ["compiledRuntimeSha256"] = Hash("Library/ScriptAssemblies/Assembly-CSharp.dll"),
                ["compiledEditorSha256"] = Hash("Library/ScriptAssemblies/Assembly-CSharp-Editor.dll") };
            try
            {
                var binding = UnityEngine.Object.FindObjectsByType<InvestigationSessionBinding>(FindObjectsInactive.Include)
                    .Single(b => b.gameObject.scene.IsValid() && b.Configuration && b.Configuration.Data);
                // This private runtime/state is never bound to the authored scene.
                var runtime = new FullInvestigationRuntime(binding.Configuration.Data.Catalog);
                var owner = new InvestigationSessionState();
                check("fresh_owner_empty", owner.Generation == 0 && owner.Current.dossier.observations.Count == 0);
                check("private_source_travel", runtime.TryTravel("workshop").Success);
                check("collect_not_recorded", runtime.TryCollect("r03").Success && ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 0);
                check("viewed_not_matched_or_recorded", runtime.TryInspect("r03").Success && ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 0);
                check("selected_option_recorded_once", runtime.TryRecordObservation("r03", 0).Success &&
                    ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 1);
                check("generic_option_does_not_mint_match", owner.Current.dossier.observations.Single().id == "r03.obs.0" &&
                    !owner.Current.dossier.observations.Any(o => o.id == "R03R12" || o.id == "T5.shoe" || o.id == "T5.fabric"));
                owner.Current.dossier.claims[0].grounds.Add("r03.obs.0");
                owner.Current.dossier.Note("GT-01", "r03.obs.0", "phù hợp");
                string original = InvestigationSerializer.Encode(owner.Current);
                var copy = owner.ReadSnapshot(); copy.dossier.observations[0].text = "isolated-copy-only";
                copy.dossier.claims[0].grounds.Clear(); copy.dossier.notes[0].mark = "mâu thuẫn";
                check("snapshot_deep_copy", InvestigationSerializer.Encode(owner.Current) == original);
                var input = owner.ReadSnapshot(); var old = owner.Current; owner.RestoreSnapshot(input);
                check("restore_replaces_owner_not_schema", owner.Generation == 1 && !ReferenceEquals(old, owner.Current) &&
                    InvestigationSerializer.Encode(owner.Current) == original);
                input.dossier.claims[0].grounds.Clear();
                check("restore_does_not_alias_input", InvestigationSerializer.Encode(owner.Current) == original);
                old.dossier.observations.Clear();
                check("old_reader_not_registry", owner.Current.dossier.observations.Count == 1 && old.dossier.observations.Count == 0);
                check("sync_current_after_replace", runtime.TryRecordObservation("r03", 1).Success &&
                    ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 1 && old.dossier.observations.Count == 0);
                check("current_dedupe", ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 0 && owner.Current.dossier.observations.Count == 2);
                var bad = owner.ReadSnapshot(); bad.version = -1; var unchanged = owner.Current; int generation = owner.Generation; bool rejected = false;
                try { owner.RestoreSnapshot(bad); } catch (InvalidOperationException) { rejected = true; }
                check("invalid_restore_atomic", rejected && ReferenceEquals(unchanged, owner.Current) && generation == owner.Generation);
                owner.Current.dossier.finalized = true; string frozen = owner.Current.dossier.ClaimSignature();
                runtime.Cancel(); runtime.TryCollect("r12"); runtime.TryInspect("r12"); runtime.TryRecordObservation("r12", 0);
                check("finalized_sync_frozen", ObservationSynchronization.SynchronizeSelected(runtime, owner.Current) == 0 && owner.Current.dossier.ClaimSignature() == frozen);
                check("generation_not_save_schema", !InvestigationSerializer.Encode(owner.Current).Contains("Generation") &&
                    owner.Current.version == 37 && owner.Current.namespaceId == "conroi.preview.prototype37");
                if (Application.isPlaying)
                {
                    var adapter = binding.Adapter; check("live_owner_bound", binding.IsBound && adapter != null && adapter.IsActive &&
                        ReferenceEquals(binding.Session, adapter.Session) && InvestigationPresentationAdapter.Current == adapter);
                    string before = InvestigationSerializer.Encode(adapter.Session); var session = adapter.Session; int gen = adapter.SessionGeneration;
                    var ownedCommand = binding.Configuration.Command; var ownedDraw = binding.GameplayHost.DrawPanel;
                    try
                    {
                        adapter.Suspend();
                        check("suspend_releases_current_callbacks", !adapter.IsActive && InvestigationPresentationAdapter.Current == null &&
                            binding.Configuration.Command != ownedCommand && binding.GameplayHost.DrawPanel != ownedDraw);
                        var legacyCommand = binding.Configuration.Command; var legacyDraw = binding.GameplayHost.DrawPanel;
                        adapter.Activate(); adapter.Activate();
                        check("activate_idempotent_same_session", adapter.IsActive && ReferenceEquals(session, adapter.Session) &&
                            adapter.SessionGeneration == gen && binding.Configuration.Command == ownedCommand && binding.GameplayHost.DrawPanel == ownedDraw);
                        adapter.Suspend();
                        check("no_delegate_chain", binding.Configuration.Command == legacyCommand && binding.GameplayHost.DrawPanel == legacyDraw);
                        // A temporary plain adapter tests release/dispose; never a new Unity object or source grant.
                        var temporary = new InvestigationPresentationAdapter(binding.Configuration, binding.Parameters.parameters,
                            binding.NotesView, binding.MechanismView, binding.ClaimsView);
                        try { check("replacement_lease_active", temporary.IsActive && InvestigationPresentationAdapter.Current == temporary); }
                        finally { temporary.Dispose(); temporary.Dispose(); }
                        check("dispose_releases_owned_lease", temporary.IsDisposed && !temporary.IsActive && InvestigationPresentationAdapter.Current == null &&
                            binding.Configuration.Command == legacyCommand && binding.GameplayHost.DrawPanel == legacyDraw);
                        bool disposedRejected = false; try { temporary.Activate(); } catch (ObjectDisposedException) { disposedRejected = true; }
                        check("disposed_cannot_reactivate", disposedRejected);
                    }
                    finally { if (!adapter.IsDisposed) adapter.Activate(); }
                    check("live_canonical_unchanged", ReferenceEquals(binding.Session, session) && InvestigationSerializer.Encode(adapter.Session) == before);
                    var read = binding.ReadSessionSnapshot(); read.dossier.claims[0].grounds.Add("isolated-reader-only");
                    if (read.dossier.observations.Count > 0) read.dossier.observations[0].text = "isolated-reader-only";
                    check("binding_snapshot_detached", InvestigationSerializer.Encode(adapter.Session) == before);
                    result["liveGeneration"] = binding.SessionGeneration;
                }
                result["status"] = "PASS";
            }
            catch (Exception error) { result["error"] = error.ToString(); }
            result["checks"] = checks;
            File.WriteAllText(output + "/result.json", result.ToString());
            File.WriteAllText(output + "/ack.json", new JObject { ["status"] = result["status"], ["sha256"] = Hash(output + "/result.json") }.ToString());
            if ((string)result["status"] != "PASS") throw new InvalidOperationException("Session registry contract FAIL; preserve receipt: " + output);
            Debug.Log("Session registry contract PASS: " + output);
        }
    }
}
