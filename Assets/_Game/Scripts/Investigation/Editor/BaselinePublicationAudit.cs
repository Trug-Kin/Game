using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Newtonsoft.Json.Linq;

namespace ConRoi.Investigation
{
    // Read-only publication evidence. Never creates or configures scene objects/assets.
    public static class BaselinePublicationAudit
    {
        public static JObject Capture()
        {
            if (Application.isPlaying) throw new InvalidOperationException("Baseline audit requires Edit Mode");
            var all=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")&&File.Exists(p)).OrderBy(p=>p).ToArray();
            var scenes=all.Where(p=>p.EndsWith(".unity")).ToArray();
            var sceneDeps=new JObject();
            foreach(var scene in scenes)sceneDeps[scene]=new JArray(AssetDatabase.GetDependencies(scene,true));
            var resources=all.Where(p=>p.Contains("/Resources/")).ToArray();
            return new JObject {
                ["status"]="READ_ONLY",["scene"]=SceneManager.GetActiveScene().path,
                ["allAssetPaths"]=new JArray(all),["sceneDependencies"]=sceneDeps,
                ["resourceDependencies"]=new JArray(resources.Length>0?AssetDatabase.GetDependencies(resources,true):Array.Empty<string>()),
                ["missingMeta"]=new JArray(all.Where(p=>!File.Exists(p+".meta"))),
                ["projectSettingsClosure"]=SettingsClosure(),
                ["defaultVolumeProfileLive"]=DefaultVolumeProfileLive(),
                ["consoleEntries"]=ConsoleEntries(),
                ["editorLog"]=Application.consoleLogPath,
                ["note"]="AssetDatabase dependencies include import dependencies; all scripts/assemblies also compile. No scene opened/saved or configuration changed."};
        }
        static JObject SettingsClosure()
        {
            var roots=new JArray();var missing=new JArray();
            foreach(var file in Directory.GetFiles("ProjectSettings","*.asset"))
            foreach(Match m in Regex.Matches(File.ReadAllText(file),@"guid:\s*([0-9a-f]{32})"))
            {
                string guid=m.Groups[1].Value;if(guid.StartsWith("0000000000000000"))continue;
                string asset=AssetDatabase.GUIDToAssetPath(guid);
                if(string.IsNullOrEmpty(asset))missing.Add(new JObject{["settingsFile"]=file,["guid"]=guid});
                else roots.Add(new JObject{["settingsFile"]=file,["asset"]=asset});
            }
            var paths=roots.Select(x=>(string)x["asset"]).Distinct().ToArray();
            return new JObject{["roots"]=roots,["missingRootGuids"]=missing,
                ["dependencies"]=new JArray(AssetDatabase.GetDependencies(paths,true)),
                ["activePipeline"]=AssetDatabase.GetAssetPath(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline),
                ["note"]="Includes dormant HDRP entry without activating it; serialized obsolete/orphan fields require separate classification."};
        }
        static JObject DefaultVolumeProfileLive()
        {
            const string path="Assets/Settings/DefaultVolumeProfile.asset";
            var profile=AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(path);
            if(!profile)return new JObject{["path"]=path,["loaded"]=false};
            return new JObject{["path"]=path,["loaded"]=true,["nullComponents"]=profile.components.Count(x=>x==null),
                ["componentTypes"]=new JArray(profile.components.Where(x=>x!=null).Select(x=>x.GetType().FullName)),
                ["note"]="Read live profile only; VolumeProfile.OnEnable in Unity removes null slots from RAM. No Inspector assignment or save performed; orphan serialized subassets remain separately reported."};
        }
        static JObject ConsoleEntries()
        {
            var assembly=typeof(EditorApplication).Assembly;
            var entries=assembly.GetType("UnityEditor.LogEntries");
            var entryType=assembly.GetType("UnityEditor.LogEntry");
            var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
            var rows=new JArray();bool started=false;
            try
            {
                var start=entries.GetMethod("StartGettingEntries",flags);
                int count=Convert.ToInt32(start.Invoke(null,null));started=true;
                var get=entries.GetMethod("GetEntryInternal",flags);
                var repeats=entries.GetMethod("GetEntryCount",flags,null,new[]{typeof(int)},null);
                for(int i=0;i<count;i++)
                {
                    object entry=Activator.CreateInstance(entryType,true);
                    get.Invoke(null,new object[]{i,entry});
                    var row=new JObject {["index"]=i};
                    foreach(var name in new[]{"message","condition","file","line","mode"})
                    {
                        var field=entryType.GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
                        if(field!=null){object value=field.GetValue(entry);row[name]=value==null?JValue.CreateNull():JToken.FromObject(value);}
                    }
                    row["repeatCount"]=repeats==null?JValue.CreateNull():JToken.FromObject(repeats.Invoke(null,new object[]{i}));
                    rows.Add(row);
                }
                return new JObject {["complete"]=true,["visibleEntryCount"]=count,["rows"]=rows,["note"]="Read current Console data without clearing or changing filters; compare full Editor log for history."};
            }
            catch(Exception e){return new JObject {["complete"]=false,["error"]=e.ToString(),["rows"]=rows};}
            finally{if(started)entries.GetMethod("EndGettingEntries",flags).Invoke(null,null);}
        }
    }
}
