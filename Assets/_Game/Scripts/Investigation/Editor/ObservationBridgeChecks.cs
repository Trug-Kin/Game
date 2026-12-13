using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using ConRoi.Investigation;

namespace ConRoi.Tests.Editor
{
    // Reads natural-gameplay captures; only detached dossier copies are mutated.
    // No scene authoring, evidence grants, profile IO or content gate changes.
    public static class ObservationBridgeChecks
    {
        static readonly string[] Stages = {
            "office_start", "t4_missing", "t4_wrong", "t4_positive", "t4_repeat",
            "t5_rotation_wrong", "t5_missing_sources", "shoe_real", "shoe_positive", "shoe_dedup",
            "coat_real", "fabric_positive", "fabric_dedup", "shoe_to_claim0", "fabric_to_claim1",
            "t9_record_early", "t9_done_before_record", "t9_return_recorded", "t9_record_dedup",
            "t10_before", "t10_contradiction", "t10_compatible", "t10_undifferentiated"
        };
        static readonly string[] Marks = { "mâu thuẫn", "phù hợp", "chưa phân biệt" };
        static string Hash(byte[] bytes)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }
        static void Require(bool value, string message)
        { if (!value) throw new InvalidOperationException(message); }
        static string LocalPath(string root, string relative)
        {
            Require(!string.IsNullOrEmpty(relative) && !Path.IsPathRooted(relative), "Expected relative evidence path");
            var full = Path.GetFullPath(Path.Combine(root, relative));
            Require(full.StartsWith(Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase), "Evidence path escaped its directory");
            return full;
        }
        static JArray Records(JObject state) => (JArray)state["observationRecords"];
        static void Same(JObject a, JObject b, params string[] fields)
        {
            foreach (var field in fields)
                Require(a[field] != null && b[field] != null && JToken.DeepEquals(a[field], b[field]), "Changed " + field);
        }
        static void Absent(JObject state, string id)
        { Require(!Records(state).Any(x => (string)x["id"] == id), "Early observation " + id); }
        static void Present(JObject state, string id, string source)
        {
            var matches = Records(state).Where(x => (string)x["id"] == id).ToArray();
            Require(matches.Length == 1 && (string)matches[0]["source"] == source &&
                (string)matches[0]["kind"] == "observation" && !string.IsNullOrWhiteSpace((string)matches[0]["text"]),
                "Missing/duplicate/wrong provenance " + id);
        }
        static InvestigationDossier CopyDossier(JObject state)
        {
            return new InvestigationDossier {
                observations = Records(state).ToObject<List<ObservationRecord>>(),
                claims = state["claims"].ToObject<List<ConclusionClaim>>(),
                notes = state["notes"].ToObject<List<HypothesisNote>>(),
                ending = (string)state["ending"], finalized = (bool)state["finalized"]
            };
        }
        static string Evaluation(InvestigationDossier dossier) => JsonUtility.ToJson(ConclusionEvaluator.Evaluate(
            new ConclusionEvaluationInput { claims = dossier.claims, observations = dossier.observations }));

        // This verifier rejects missing/early/duplicate/changed snapshots; it cannot prove that
        // a human supplied honest captures. Source/GUI/log review remains a separate acceptance step.
        public static JArray VerifyStates(IDictionary<string, JObject> states)
        {
            var checks = new JArray();
            Action<string, Action> check = (name, test) => {
                test(); checks.Add(new JObject { ["id"] = name, ["pass"] = true });
            };
            foreach (var stage in Stages)
            {
                Require(states.ContainsKey(stage), "Missing stage " + stage);
                var state = states[stage]; var records = Records(state);
                Require(records != null && records.Count == records.Select(x => (string)x["id"]).Distinct().Count(), "Duplicate IDs " + stage);
                Require(state["reviewedFlags"]?.Type == JTokenType.Integer && (int)state["reviewedFlags"] == 0 &&
                    state["fallChainReviewed"]?.Type == JTokenType.Boolean && !(bool)state["fallChainReviewed"], "Content gate changed " + stage);
            }
            check("clean_native_session", () => Require(Records(states["office_start"]).Count == 0 &&
                ((JArray)states["office_start"]["notes"]).Count == 0 && !(bool)states["office_start"]["finalized"], "Native session was seeded"));
            check("t4_missing_wrong_no_grant", () => { Absent(states["t4_missing"], "R03R12"); Absent(states["t4_wrong"], "R03R12"); });
            check("t4_correct_provenance", () => Present(states["t4_positive"], "R03R12", "T4_REPAIR_MATCH_TEST_ONLY"));
            check("t4_repeat_preserves_registry", () => Same(states["t4_positive"], states["t4_repeat"], "observationRecords"));
            check("t5_wrong_and_missing_sources_no_grant", () => {
                foreach (var stage in new[] { "t5_rotation_wrong", "t5_missing_sources" }) {
                    Absent(states[stage], "T5.shoe"); Absent(states[stage], "T5.fabric");
                }
                Require(!(bool)states["t5_missing_sources"]["samplePermission"], "Permission negative case not exercised");
            });
            foreach (var pair in new[] { new[] { "shoe", "shoe", "shoeprint" }, new[] { "fabric", "coat", "fabric" } })
            {
                string mode = pair[0], real = pair[1] + "_real", positive = mode + "_positive";
                check(mode + "_source_and_delayed_grant", () => {
                    Require((string)states[real]["lastWorldKey"] == "evidence." + pair[1], "Wrong source");
                    Absent(states[real], "T5." + mode);
                    var state = states[positive]; Require((bool)state["samplePermission"], "No sample permission");
                    foreach (var source in pair.Skip(1)) Require(((JArray)state["evidence"]).Any(x =>
                        (string)x["id"] == source && (bool)x["viewed"]), "Source not viewed " + source);
                    Present(state, "T5." + mode, "T5_PHYSICAL_MATCH_TEST_ONLY");
                });
                check(mode + "_dedupe", () => Same(states[positive], states[mode + "_dedup"], "observationRecords"));
            }
            check("claims_use_recorded_t5", () => {
                foreach (var pair in new[] { new[] { "shoe_to_claim0", "T5.shoe" }, new[] { "fabric_to_claim1", "T5.fabric" } })
                    Require(((JArray)states[pair[0]]["claims"]).Any(c => ((JArray)c["grounds"]).Any(g => (string)g == pair[1])) &&
                        Records(states[pair[0]]).Any(o => (string)o["id"] == pair[1]), "UI ground not backed by observation");
            });
            check("finite_return_requires_explicit_record", () => {
                Absent(states["t9_record_early"], "T9.return"); Absent(states["t9_done_before_record"], "T9.return");
                Require((string)states["t9_done_before_record"]["trial"] == "T9-04" &&
                    (double)states["t9_done_before_record"]["angle"] == 0, "Finite-return done stage missing");
                Present(states["t9_return_recorded"], "model.T9-04", "TEST_ONLY_MODEL");
                Present(states["t9_return_recorded"], "T9.return", "TEST_ONLY_MODEL");
            });
            check("finite_return_dedupe", () => Same(states["t9_return_recorded"], states["t9_record_dedup"], "observationRecords"));
            var before = states["t10_before"]; var stages = new[] { "t10_contradiction", "t10_compatible", "t10_undifferentiated" };
            JToken identity = null;
            for (int index = 0; index < stages.Length; index++)
            {
                int i = index;
                check("native_t10_" + i, () => {
                    var state = states[stages[i]];
                    Same(before, state, "claims", "gradeInputSignature", "ending", "observationRecords", "finalized");
                    Require((string)state["page"] == "T10" && !(bool)state["finalized"], "T10 not editable");
                    var notes = (JArray)state["notes"]; Require(notes.Count == 1 && (string)notes[0]["mark"] == Marks[i], "Three marks must update one note");
                    var key = new JArray(notes[0]["hypothesis"], notes[0]["observation"]);
                    if (identity == null) identity = key; else Require(JToken.DeepEquals(identity, key), "Mark changed a different note");
                    Require(Records(state).Any(o => (string)o["id"] == (string)notes[0]["observation"]), "Unseen note observation");
                });
            }
            check("cloned_dossier_all_marks_preserve_evaluation", () => {
                var original = CopyDossier(before); string signature = original.ClaimSignature(), result = Evaluation(original);
                string claims = JsonUtility.ToJson(new ConclusionEvaluationInput { claims = original.claims, observations = original.observations });
                int n = 0;
                foreach (var mark in Marks) foreach (var observation in original.observations)
                    for (int hypothesis = 1; hypothesis <= 6; hypothesis++) {
                        var clone = CopyDossier(before); clone.Note("GT-" + hypothesis.ToString("D2"), observation.id, mark);
                        Require(clone.ClaimSignature() == signature && Evaluation(clone) == result && clone.ending == original.ending &&
                            JsonUtility.ToJson(new ConclusionEvaluationInput { claims = clone.claims, observations = clone.observations }) == claims,
                            "Detached note changed claims/signature/evaluator/ending"); n++;
                    }
                Require(n >= 54, "Insufficient observed-source matrix");
            });
            check("cloned_finalized_note_is_rejected", () => {
                var clone = CopyDossier(before); clone.finalized = true; string frozen = JsonUtility.ToJson(clone); bool rejected = false;
                try { clone.Note("GT-01", clone.observations[0].id, Marks[0]); } catch (InvalidOperationException) { rejected = true; }
                Require(rejected && JsonUtility.ToJson(clone) == frozen, "Finalized notes changed");
            });
            return checks;
        }

        [MenuItem("CON RỐI/Validation/Investigation/Verify observation bridge evidence")]
        static void Run()
        {
            Require(!Application.isPlaying && !EditorApplication.isCompiling, "Verify saved captures in idle Edit Mode");
            string selected = EditorUtility.OpenFilePanel("Select fresh observation bridge case manifest", "LocalPreviewEvidence", "json");
            if (string.IsNullOrEmpty(selected)) return;
            string output = "LocalPreviewEvidence/ObservationBridgeChecks/" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(output); var result = new JObject { ["status"] = "FAIL", ["utc"] = DateTime.UtcNow.ToString("O"),
                ["scope"] = "Saved native telemetry assertions and isolated cloned-dossier evaluation; human gameplay acceptance is separate" };
            try {
                Require(Path.GetFullPath(selected).StartsWith(Path.GetFullPath("LocalPreviewEvidence") + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase), "Only local test evidence is accepted");
                byte[] manifestBytes = File.ReadAllBytes(selected); var manifest = JObject.Parse(System.Text.Encoding.UTF8.GetString(manifestBytes));
                Require((string)manifest["schema"] == "conroi-observation-bridge-cases/v1", "Unknown manifest schema");
                result["packageNonce"] = manifest["packageNonce"]?.DeepClone(); result["source"] = manifest["source"]?.DeepClone();
                result["manifestSha256"] = Hash(manifestBytes);
                foreach (var name in new[] { "Assembly-CSharp.dll", "Assembly-CSharp-Editor.dll" })
                    Require((string)manifest["source"]?["compiledSha256"]?[name] == Hash(File.ReadAllBytes("Library/ScriptAssemblies/" + name)), "Compiled assembly changed " + name);
                var states = new Dictionary<string, JObject>(); string root = Path.GetDirectoryName(selected);
                foreach (var stage in Stages) {
                    var row = manifest["cases"]?[stage]; Require(row != null, "Missing case " + stage);
                    byte[] bytes = File.ReadAllBytes(LocalPath(root, (string)row["path"])); Require(Hash(bytes) == (string)row["sha256"], "Case hash mismatch " + stage);
                    Require(DateTime.Parse((string)row["utc"]).ToUniversalTime() >= DateTime.Parse((string)manifest["startedUtc"]).ToUniversalTime(), "Stale case " + stage);
                    states.Add(stage, JObject.Parse(System.Text.Encoding.UTF8.GetString(bytes)));
                }
                result["checks"] = VerifyStates(states);
                var negative = new JArray();
                Action<string, Action<Dictionary<string, JObject>>> rejects = (id, mutate) => {
                    var changed = states.ToDictionary(x => x.Key, x => (JObject)x.Value.DeepClone()); mutate(changed); bool rejected = false;
                    try { VerifyStates(changed); } catch (InvalidOperationException) { rejected = true; }
                    Require(rejected, "Verifier failed negative case " + id); negative.Add(new JObject { ["id"] = id, ["pass"] = true });
                };
                rejects("missing_stage", s => s.Remove("t4_wrong"));
                rejects("early_grant", s => Records(s["t4_missing"]).Add(Records(s["t4_positive"])[0].DeepClone()));
                rejects("duplicate", s => Records(s["shoe_positive"]).Add(Records(s["shoe_positive"])[0].DeepClone()));
                rejects("notes_leak_grade", s => s["t10_compatible"]["gradeInputSignature"] = "changed-only-in-negative-fixture");
                rejects("ending_leak", s => s["t10_undifferentiated"]["ending"] = "changed-only-in-negative-fixture");
                result["negativeFixtureChecks"] = negative; result["status"] = "PASS";
            } catch (Exception error) { result["error"] = error.ToString(); }
            string text = result.ToString(); File.WriteAllText(output + "/result.json", text);
            File.WriteAllText(output + "/ack.json", new JObject { ["status"] = result["status"], ["resultSha256"] = Hash(File.ReadAllBytes(output + "/result.json")),
                ["packageNonce"] = result["packageNonce"], ["scope"] = result["scope"] }.ToString());
            if ((string)result["status"] != "PASS") throw new InvalidOperationException("Observation bridge checks FAIL; preserve receipt: " + output);
            Debug.Log("Observation bridge checks PASS; telemetry/clone only, not content acceptance: " + output);
        }
    }
}
