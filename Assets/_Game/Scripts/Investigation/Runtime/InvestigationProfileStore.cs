using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using UnityEngine;

namespace ConRoi.Investigation
{
    [Serializable] public sealed class InvestigationProfileEnvelope
    {
        public string payload,sha256;
    }
    // Append-only own namespace, no migration, no File.Replace and no old-profile access.
    public sealed class InvestigationProfileStore
    {
        public static bool IoStopped {get;private set;}
        public static string FirstFailure {get;private set;}
        public readonly string Profile;
        public string LastCommitted {get;private set;}
        public InvestigationProfileStore(string profile)
        {
            var root=Path.GetFullPath(Path.Combine(Application.dataPath,"../PreviewProfiles"));
            var full=Path.GetFullPath(profile);
            var name=Path.GetFileName(full);
            if(!string.Equals(Path.GetDirectoryName(full),root,StringComparison.OrdinalIgnoreCase)||
                !name.StartsWith("prototype37_",StringComparison.Ordinal)||
                !Guid.TryParseExact(name.Substring("prototype37_".Length),"N",out _))
                throw new ArgumentException("Only a NEW prototype37_UUID profile is permitted");
            // A fresh store cannot adopt a directory that already exists.
            if(Directory.Exists(full))throw new InvalidOperationException("Refuse existing profile");
            Profile=full;
        }
        static string Digest(string s)
        {
            using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-","").ToLowerInvariant();
        }
        void Stop(Exception e,string memory)
        {
            IoStopped=true;FirstFailure=e.ToString();
            Debug.LogError("Prototype37 IO STOPPED; IO-OPEN-01 OPEN. No retry. Profile="+Profile+
                "\n"+FirstFailure+"\nPreserved in-memory snapshot:\n"+memory);
        }
        public bool Save(InvestigationSession value)
        {
            if(IoStopped)return false;
            string memory=InvestigationSerializer.Encode(value);
            try
            {
                Validate(value);
                Directory.CreateDirectory(Profile);
                var directory=Path.Combine(Profile,"Prototype37");
                Directory.CreateDirectory(directory);
                var path=Path.Combine(directory,DateTime.UtcNow.Ticks+"_"+Guid.NewGuid().ToString("N")+".json");
                var bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(new InvestigationProfileEnvelope {
                    payload=memory,sha256=Digest(memory)},true));
                using(var stream=new FileStream(path+".pending",FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {stream.Write(bytes,0,bytes.Length);stream.Flush(true);}
                File.Move(path+".pending",path);LastCommitted=path;return true;
            }
            catch(Exception e){Stop(e,memory);return false;}
        }
        public bool Load(out InvestigationSession value)
        {
            value=null;if(IoStopped)return false;
            try
            {
                if(string.IsNullOrEmpty(LastCommitted))throw new InvalidOperationException("No committed snapshot in this session");
                var e=JsonUtility.FromJson<InvestigationProfileEnvelope>(File.ReadAllText(LastCommitted));
                if(e==null||string.IsNullOrEmpty(e.payload)||e.sha256!=Digest(e.payload))
                    throw new InvalidDataException("Snapshot digest mismatch");
                var incoming=InvestigationSerializer.DecodeSession(e.payload);Validate(incoming);
                value=incoming;return true;
            }
            catch(Exception e){Stop(e,"Load did not replace active state");return false;}
        }
        public static void Validate(InvestigationSession s)
        {
            if(s==null||s.version!=37||s.namespaceId!="conroi.preview.prototype37"||
                s.gddHash!="d9feebf0976867e341b93f3a40a2215a446a37a357c4132425132bf329e48402"||
                s.dossier==null||s.dossier.observations==null||s.dossier.claims==null||s.dossier.notes==null||
                s.dossier.observations.Any(o=>o==null||string.IsNullOrEmpty(o.id))||
                s.dossier.observations.Select(o=>o.id).Distinct().Count()!=s.dossier.observations.Count||
                s.dossier.notes.Any(n=>n==null||!s.dossier.observations.Any(o=>o.id==n.observation)||
                    !new[]{"mâu thuẫn","phù hợp","chưa phân biệt"}.Contains(n.mark)))
                throw new InvalidDataException("Invalid prototype37 snapshot");
            ConclusionEvaluator.Evaluate(new ConclusionEvaluationInput {
                claims=s.dossier.claims,observations=s.dossier.observations});
            if(s.mechanism!=null)new MechanismSimulation(s.mechanism);
        }
    }
}
