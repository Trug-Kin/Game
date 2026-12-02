using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace ConRoi.Investigation
{
    [Serializable] public sealed class ObservationRecord
    {
        public string id,source,kind,text;
    }
    [Serializable] public sealed class ConclusionClaim
    {
        public string id,claim=""; public List<string> grounds=new List<string>();
    }
    [Serializable] public sealed class HypothesisNote
    {
        public string hypothesis,observation,mark;
    }
    [Serializable] public sealed class InvestigationDossier
    {
        public List<ObservationRecord> observations=new List<ObservationRecord>();
        public List<ConclusionClaim> claims=new List<ConclusionClaim> {
            new ConclusionClaim{id="presence"},new ConclusionClaim{id="fall"}};
        public List<HypothesisNote> notes=new List<HypothesisNote>();
        public string confirmation="",ending="";
        public bool finalized;
        public void Note(string hypothesis,string observation,string mark)
        {
            if(finalized)throw new InvalidOperationException("Dossier finalized");
            if(!observations.Any(o=>o.id==observation))throw new ArgumentException("An unseen observation cannot be annotated");
            if(!new[]{"mâu thuẫn","phù hợp","chưa phân biệt"}.Contains(mark))throw new ArgumentException("Invalid note");
            notes.RemoveAll(n=>n.hypothesis==hypothesis&&n.observation==observation);
            notes.Add(new HypothesisNote{hypothesis=hypothesis,observation=observation,mark=mark});
            // Not an assessment input; no conclusion state is changed.
        }
        public string ClaimSignature()=>JsonUtility.ToJson(new ConclusionEvaluationInput {
            claims=claims,observations=observations});
    }
    // Deliberately no T10, letters, motive, timing or intention fields in this input.
    [Serializable] public sealed class ConclusionEvaluationInput
    {
        public List<ConclusionClaim> claims;
        public List<ObservationRecord> observations;
    }
    [Serializable] public sealed class ConclusionEvaluationResult
    {
        public string ending;
        public string[] conclusions;
        public string contentGate="INCONCLUSIVE";
        public string explanation="chưa nghiệm thu; rubric chưa review. Mở trước rồi ngã sau chưa phân biệt được; "+
            "ghi chú người chơi không được xác nhận. Không suy ý định hay quyết định bắt người từ thư/động cơ. "+
            "Chuỗi vận hành D chưa duyệt đủ.";
    }
    public static class ConclusionEvaluator
    {
        public static readonly string[] Presence={"P2.order","P2.staged","T5.shoe","R03R12"};
        public static readonly string[] Fall={"P1.open","T7.box","T8.busy","T8.reach","T9.return",
            "T9.Mdust","T9.Dmark","T9.nowedge","T5.fabric","P2.order","P2.staged","T5.shoe","R03R12"};
        public static ConclusionEvaluationResult Evaluate(ConclusionEvaluationInput input)
        {
            if(input==null||input.claims==null||input.observations==null||
                input.claims.Count!=2||input.claims.Select(c=>c.id).Distinct().Count()!=2||
                !new[]{"presence","fall"}.All(id=>input.claims.Any(c=>c.id==id)))
                throw new ArgumentException("Exactly two prototype conclusions required");
            var results=new List<string>();
            foreach(string id in new[]{"presence","fall"})
            {
                var c=input.claims.Single(x=>x.id==id);
                if(string.IsNullOrEmpty(c.claim)){results.Add("Chưa đủ chứng minh");continue;}
                var needed=id=="presence"?Presence:Fall;
                bool valid=c.claim=="khai"&&c.grounds!=null&&needed.All(g=>
                    c.grounds.Contains(g)&&input.observations.Any(o=>o.id==g&&
                        o.kind=="observation"&&!string.IsNullOrWhiteSpace(o.source)));
                results.Add(valid?"supported_fixture":"unsupported_or_wrong");
            }
            return new ConclusionEvaluationResult {conclusions=results.ToArray(),
                ending=results.Contains("unsupported_or_wrong")?"A-sai":
                    results.Contains("Chưa đủ chứng minh")?"A-treo":"C"};
        }
    }
    [Serializable] public sealed class InvestigationSession
    {
        public int version=37;
        public string namespaceId="conroi.preview.prototype37";
        public string gddHash="d9feebf0976867e341b93f3a40a2215a446a37a357c4132425132bf329e48402";
        public string baseState="",page="T9";
        public bool running;
        public T9Snapshot mechanism;
        public InvestigationDossier dossier=new InvestigationDossier();
    }
}
