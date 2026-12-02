using System;
using System.IO;
using System.Text;

namespace ConRoi.Investigation.V36.R107
{
    // One writer per profile. Load reads only the committed destination, never .tmp.
    internal static class InvestigationSaveFile
    {
        internal static void Write(string path, string json)
        {
            Write(path, json, (stream, bytes) => stream.Write(bytes, 0, bytes.Length));
        }

        // Private write seam permits a controlled partial-write IOException in Editor checks.
        // Production always uses the overload above; there is no configurable fault hook.
        static void Write(string path, string json, Action<FileStream, byte[]> write)
        {
            string trace=Guid.NewGuid().ToString("N"),temp=path+".tmp",stage="begin";
            bool diagnostic=path.Replace('\\','/').Contains("/PreviewProfiles/feedback06-") || path.Replace('\\','/').Contains("/PreviewProfiles/feedback07-");
            try {
                PreviewTrace(diagnostic,trace,stage,path,temp,null);
                stage="mkdir";Directory.CreateDirectory(Path.GetDirectoryName(path));
                byte[] bytes=new UTF8Encoding(false).GetBytes(json);
                stage="open-temp";PreviewTrace(diagnostic,trace,stage,path,temp,null);
                using(var stream=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.Read)) {
                    stage="write";write(stream,bytes);PreviewTrace(diagnostic,trace,stage,path,temp,null);
                    stage="flush";stream.Flush(true);PreviewTrace(diagnostic,trace,stage,path,temp,null);
                }
                stage="disposed";PreviewTrace(diagnostic,trace,stage,path,temp,null);
                stage=File.Exists(path)?"replace":"move";PreviewTrace(diagnostic,trace,stage,path,temp,null);
                if(stage=="replace")File.Replace(temp,path,null);else File.Move(temp,path);
                stage="committed";PreviewTrace(diagnostic,trace,stage,path,temp,null);
            } catch(Exception ex) {PreviewTrace(diagnostic,trace,stage+"-failed",path,temp,ex);throw;}
        }
        static object PreviewFileState(string path) {
            try { if(!File.Exists(path))return new {exists=false};var f=new FileInfo(path);
                return new {exists=true,length=f.Length,attributes=f.Attributes.ToString(),lastWriteUtc=f.LastWriteTimeUtc.ToString("O")};
            } catch(Exception e){return new {snapshotError=e.ToString()};}
        }
        // PREVIEW LOCAL, bounded feedback06/07 profiles only; no payload or HUD diagnostic detail.
        static void PreviewTrace(bool enabled,string trace,string stage,string path,string temp,Exception ex) {
            if(!enabled)return;
            try {var log=System.IO.Path.GetFullPath(path.Replace('\\','/').Contains("/PreviewProfiles/feedback07-")?"LocalPreviewEvidence/feedback-07/io.jsonl":"LocalPreviewEvidence/feedback-06/io.jsonl");
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(log));
                var entry=new {utc=DateTime.UtcNow.ToString("O"),trace,stage,path,temp,thread=System.Threading.Thread.CurrentThread.ManagedThreadId,
                    backup=(string)null, destinationState=PreviewFileState(path),sourceState=PreviewFileState(temp),exists=File.Exists(path),tempExists=File.Exists(temp),hresult=ex==null?0:ex.HResult,nativeCode=ex!=null&&(((uint)ex.HResult>>16)&0x1fff)==7?(int?)(ex.HResult&65535):null,hresultHex=ex==null?null:"0x"+ex.HResult.ToString("X8"),exceptionType=ex?.GetType().FullName,exception=ex?.ToString()};
                File.AppendAllText(log,Newtonsoft.Json.JsonConvert.SerializeObject(entry)+Environment.NewLine);
            } catch { /* Diagnostic sink must not change IO semantics. */ }
        }
    }
}
