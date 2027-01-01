#if UNITY_EDITOR
// Copy this file into Assets/Editor/. Select FBX files or folders in the Project
// window, then run Tools > Animation > Apply Sidecar Animation Events.
// Keep <clip>.events.json next to <clip>.fbx.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ApplyAnimationEvents
{
    [Serializable] private class EventData
    {
        public string name;
        public string functionName;
        public int frame;
        public float time;
        public float normalizedTime;
        public string stringParameter;
        public float floatParameter;
        public int intParameter;
    }

    [Serializable] private class Sidecar
    {
        public string clip;
        public int fps;
        public EventData[] events;
    }

    [MenuItem("Tools/Animation/Apply Sidecar Animation Events")]
    public static void ApplySelected()
    {
        var fbx = new HashSet<string>();
        foreach (var obj in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            if (AssetDatabase.IsValidFolder(path))
            {
                foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { path }))
                    fbx.Add(AssetDatabase.GUIDToAssetPath(guid));
            }
            else if (path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
                fbx.Add(path);
        }

        int applied = 0;
        foreach (string path in fbx)
        {
            string json = Path.ChangeExtension(path, ".events.json");
            if (!File.Exists(json)) continue;
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) continue;
            var data = JsonUtility.FromJson<Sidecar>(File.ReadAllText(json));
            var clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0)
                clips = importer.defaultClipAnimations;
            if (clips.Length != 1)
            {
                Debug.LogError("Expected one animation take in " + path + ", found " + clips.Length);
                continue;
            }
            var clip = clips[0];
            clip.name = data.clip;
            // Replace existing events on this clip with the sidecar contents.
            clip.events = (data.events ?? new EventData[0]).Select(e => new AnimationEvent
            {
                functionName = e.functionName,
                time = e.normalizedTime,
                stringParameter = e.stringParameter ?? "",
                floatParameter = e.floatParameter,
                intParameter = e.intParameter
            }).ToArray();
            importer.clipAnimations = new[] { clip };
            importer.SaveAndReimport();
            applied++;
        }
        Debug.Log("Applied animation event sidecars to " + applied + " FBX file(s).");
    }
}
#endif
