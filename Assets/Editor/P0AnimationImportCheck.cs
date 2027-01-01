#if UNITY_EDITOR
// P0 hero animation import tools for Unity 6000.7.1f1.
// Held for QA review. Intended location after review and a successful compile: Assets/Editor/P0AnimationImportCheck.cs.
// Hero clips and their <clip>.events.json sidecars live in Assets/_Game/Characters/Protagonist/Animations/,
// the same folder as the parkour clips.
//
// Two menu items:
//   Tools > P0 Apply Import Settings
//       MODIFIES ASSETS. Sets each clip FBX in the folder to Humanoid, copies the hero avatar,
//       names the clip after the file, sets looping for the loop clips, locks the root, turns mirror off,
//       writes the sidecar events using normalizedTime, and calls SaveAndReimport on each FBX.
//       Then validates the result and writes p0_import_report.txt to the project root.
//   Tools > P0 Import Check
//       READ-ONLY. Reports the current import settings, avatar, clip data and sidecar events.
//       Never changes an importer and never reimports. Writes p0_import_check_report.txt to the project root.
//
// Batch mode:
//   Unity -batchmode -quit -projectPath <project> -executeMethod P0AnimationImportCheck.ApplyBatch
//   Unity -batchmode -quit -projectPath <project> -executeMethod P0AnimationImportCheck.CheckBatch
// Neither tool modifies the hero model importer.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class P0AnimationImportCheck
{
    const string ClipFolder = "Assets/_Game/Characters/Protagonist/Animations";
    const string HeroModel = "Assets/_Game/Characters/Protagonist/protagonist_rigged_hairslot.fbx";
    const string ApplyReport = "p0_import_report.txt";
    const string CheckReport = "p0_import_check_report.txt";
    // Loop manifest. A clip loops only if its name is listed here; every other clip is one-shot.
    // Names are matched case-insensitively, so the parkour clips (Hero_WallRun etc.) are covered.
    // Parkour loops: Hero_WallRun and Hero_CliffDive_Loop. Hero_WallJump, Hero_CliffDive and
    // Hero_SelfCatch are one-shot.
    static readonly HashSet<string> LoopClips = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
        "hero_idle_combat", "hero_walk", "hero_run", "hero_fall", "hero_strafe_l", "hero_strafe_r",
        "Hero_WallRun", "Hero_CliffDive_Loop" };

    // Same sidecar schema and event mapping as ApplyAnimationEvents.cs:
    // AnimationEvent.time = event.normalizedTime, functionName and parameters copied as stored.
    [Serializable] class EventData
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
    [Serializable] class Sidecar { public string clip; public int fps; public int startFrame; public int endFrame; public EventData[] events; }

    static string ProjectRoot() { return Directory.GetParent(Application.dataPath).FullName; }
    static string ReportPath(string file) { return Path.Combine(ProjectRoot(), file); }

    static string SidecarPath(string fbxAssetPath)
    {
        // <clip>.events.json beside <clip>.fbx, resolved on disk from the project root.
        string rel = Path.ChangeExtension(fbxAssetPath, ".events.json");
        return Path.Combine(ProjectRoot(), rel);
    }

    static bool IsHeroClip(string path)
    {
        string n = Path.GetFileNameWithoutExtension(path);
        // Case-insensitive so the capitalised parkour clips (Hero_WallRun, Hero_WallJump,
        // Hero_CliffDive, Hero_CliffDive_Loop, Hero_SelfCatch) are included too.
        return path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) && n.StartsWith("hero_", StringComparison.OrdinalIgnoreCase);
    }

    [MenuItem("Tools/P0 Apply Import Settings")]
    public static void ApplyMenu()
    {
        bool ok = EditorUtility.DisplayDialog(
            "P0 Apply Import Settings",
            "This MODIFIES the hero clip FBX importers in " + ClipFolder + " and REIMPORTS each of those assets " +
            "(SaveAndReimport). It sets Humanoid with the hero avatar, clip names, loop flags, root locks, " +
            "mirror off, and replaces clip animation events with the .events.json sidecar events.\n\n" +
            "Use Tools > P0 Import Check to report without changing anything.",
            "Apply and reimport", "Cancel");
        if (ok) Apply();
    }

    [MenuItem("Tools/P0 Import Check")]
    public static void CheckMenu() { Check(); }

    public static void ApplyBatch() { if (!Apply()) EditorApplication.Exit(1); }
    public static void CheckBatch() { if (!Check()) EditorApplication.Exit(1); }

    static bool HeroAvatar(StringBuilder log, out Avatar heroAvatar, out ModelImporter heroImporter)
    {
        heroImporter = AssetImporter.GetAtPath(HeroModel) as ModelImporter;
        heroAvatar = AssetDatabase.LoadAllAssetsAtPath(HeroModel).OfType<Avatar>().FirstOrDefault();
        if (heroImporter == null || heroAvatar == null)
        {
            log.AppendLine("FAIL hero model or avatar not found at " + HeroModel);
            return false;
        }
        log.AppendLine("Hero avatar: human=" + heroAvatar.isHuman + " valid=" + heroAvatar.isValid +
                       " animationType=" + heroImporter.animationType);
        return heroAvatar.isHuman && heroAvatar.isValid;
    }

    static List<string> ClipPaths(StringBuilder log)
    {
        var list = new List<string>();
        if (!AssetDatabase.IsValidFolder(ClipFolder))
        {
            log.AppendLine("FAIL folder missing: " + ClipFolder);
            return list;
        }
        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { ClipFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            // hero_*.fbx and Hero_*.fbx (parkour clips), matched case-insensitively.
            if (IsHeroClip(path)) list.Add(path);
        }
        list.Sort(StringComparer.Ordinal);
        return list;
    }

    static Sidecar ReadSidecar(string fbxAssetPath, StringBuilder log, string clipName)
    {
        string p = SidecarPath(fbxAssetPath);
        if (!File.Exists(p)) { log.AppendLine("NOTE " + clipName + " has no sidecar"); return null; }
        return JsonUtility.FromJson<Sidecar>(File.ReadAllText(p));
    }

    static AnimationEvent[] SidecarEvents(Sidecar s)
    {
        return (s.events ?? new EventData[0]).Select(e => new AnimationEvent
        {
            functionName = e.functionName,
            time = e.normalizedTime,
            stringParameter = e.stringParameter ?? "",
            floatParameter = e.floatParameter,
            intParameter = e.intParameter
        }).ToArray();
    }

    // ---------- Apply (modifies and reimports) ----------
    public static bool Apply()
    {
        var log = new StringBuilder();
        int failures = 0;
        log.AppendLine("P0 Apply Import Settings (modifies and reimports clip FBXs), " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " local time");
        Avatar heroAvatar; ModelImporter heroImporter;
        bool heroOk = HeroAvatar(log, out heroAvatar, out heroImporter);
        if (heroAvatar == null || heroImporter == null) { Write(ApplyReport, log); return false; }
        if (!heroOk) failures++;

        var paths = ClipPaths(log);
        if (paths.Count == 0) { log.AppendLine("FAIL no hero_*.fbx or Hero_*.fbx in " + ClipFolder); Write(ApplyReport, log); return false; }

        foreach (string path in paths)
        {
            string clipName = Path.GetFileNameWithoutExtension(path);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) { log.AppendLine("FAIL no importer " + path); failures++; continue; }

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
            importer.sourceAvatar = heroAvatar;
            importer.importAnimation = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;

            var clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0) clips = importer.defaultClipAnimations;
            bool loop = LoopClips.Contains(clipName);
            Sidecar sidecar = ReadSidecar(path, log, clipName);
            for (int i = 0; i < clips.Length; i++)
            {
                clips[i].name = clips.Length == 1 ? clipName : clipName + "_" + i;
                clips[i].loopTime = loop;
                clips[i].lockRootRotation = true;
                clips[i].lockRootHeightY = true;
                clips[i].lockRootPositionXZ = true;
                clips[i].keepOriginalOrientation = true;
                clips[i].keepOriginalPositionY = true;
                clips[i].keepOriginalPositionXZ = true;
                clips[i].mirror = false; // never mirror hero clips
                if (sidecar != null && clips.Length == 1)
                    clips[i].events = SidecarEvents(sidecar);
            }
            importer.clipAnimations = clips;
            importer.SaveAndReimport();

            var issues = Validate(path, clipName, loop, sidecar, heroImporter);
            if (issues.Count > 0) failures++;
            log.AppendLine((issues.Count == 0 ? "PASS " : "FAIL ") + clipName + " loop=" + loop +
                           (issues.Count > 0 ? " :: " + string.Join("; ", issues) : ""));
        }
        return Finish(log, failures, ApplyReport);
    }

    // ---------- Check (read-only) ----------
    public static bool Check()
    {
        var log = new StringBuilder();
        int failures = 0;
        log.AppendLine("P0 Import Check (read-only, nothing modified or reimported), " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " local time");
        Avatar heroAvatar; ModelImporter heroImporter;
        bool heroOk = HeroAvatar(log, out heroAvatar, out heroImporter);
        if (heroAvatar == null || heroImporter == null) { Write(CheckReport, log); return false; }
        if (!heroOk) failures++;

        var paths = ClipPaths(log);
        if (paths.Count == 0) { log.AppendLine("FAIL no hero_*.fbx or Hero_*.fbx in " + ClipFolder); Write(CheckReport, log); return false; }

        foreach (string path in paths)
        {
            string clipName = Path.GetFileNameWithoutExtension(path);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) { log.AppendLine("FAIL no importer " + path); failures++; continue; }
            bool loop = LoopClips.Contains(clipName);
            Sidecar sidecar = ReadSidecar(path, log, clipName);
            var issues = Validate(path, clipName, loop, sidecar, heroImporter);

            if (importer.animationType != ModelImporterAnimationType.Human) issues.Add("animationType " + importer.animationType);
            if (importer.avatarSetup != ModelImporterAvatarSetup.CopyFromOther) issues.Add("avatarSetup " + importer.avatarSetup);
            if (importer.sourceAvatar != heroAvatar) issues.Add("sourceAvatar is not the hero avatar");
            var clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0) issues.Add("clip settings not applied yet (run Tools > P0 Apply Import Settings)");
            else
            {
                if (clips.Length == 1 && clips[0].name != clipName) issues.Add("clip name " + clips[0].name);
                if (clips[0].loopTime != loop) issues.Add("loopTime " + clips[0].loopTime);
                if (clips[0].mirror) issues.Add("mirror is on");
                if (sidecar != null && clips.Length == 1)
                {
                    var want = SidecarEvents(sidecar);
                    var have = clips[0].events ?? new AnimationEvent[0];
                    if (have.Length != want.Length) issues.Add("events " + have.Length + " != sidecar " + want.Length);
                    else
                        for (int i = 0; i < want.Length; i++)
                            if (have[i].functionName != want[i].functionName || Mathf.Abs(have[i].time - want[i].time) > 1e-4f ||
                                (have[i].stringParameter ?? "") != want[i].stringParameter)
                                issues.Add("event " + i + " differs from sidecar");
                }
            }
            if (issues.Count > 0) failures++;
            log.AppendLine((issues.Count == 0 ? "PASS " : "FAIL ") + clipName + " loop=" + loop +
                           (issues.Count > 0 ? " :: " + string.Join("; ", issues) : ""));
        }
        return Finish(log, failures, CheckReport);
    }

    static List<string> Validate(string path, string clipName, bool loop, Sidecar sidecar, ModelImporter heroImporter)
    {
        var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
        var anims = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                    .Where(c => !c.name.StartsWith("__preview__")).ToArray();
        var issues = new List<string>();
        if (avatar == null) issues.Add("no avatar");
        else { if (!avatar.isHuman) issues.Add("avatar not human"); if (!avatar.isValid) issues.Add("avatar invalid"); }
        if (anims.Length == 0) issues.Add("no animation clip");
        foreach (var c in anims)
        {
            if (!c.isHumanMotion) issues.Add(c.name + " not human motion");
            if (Mathf.Abs(c.frameRate - 30f) > 0.01f) issues.Add(c.name + " frameRate " + c.frameRate);
            if (loop && !c.isLooping) issues.Add(c.name + " not looping");
            if (sidecar != null && sidecar.endFrame > 0)
            {
                int frames = Mathf.RoundToInt(c.length * c.frameRate) + 1;
                if (Mathf.Abs(frames - sidecar.endFrame) > 1) issues.Add(c.name + " frames " + frames + " != sidecar " + sidecar.endFrame);
            }
        }
        foreach (var bone in new[] { HumanBodyBones.Hips, HumanBodyBones.Head, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
        {
            int idx = Array.FindIndex(heroImporter.humanDescription.human, h => h.humanName == HumanTrait.BoneName[(int)bone]);
            if (heroImporter.humanDescription.human.Length > 0 && idx < 0) issues.Add("hero avatar missing " + bone);
        }
        return issues;
    }

    static bool Finish(StringBuilder log, int failures, string report)
    {
        log.AppendLine("failures: " + failures);
        log.AppendLine("Manual checks: open each clip in the Animation window on the hero avatar; confirm the katana stays on the LEFT hip, the astral left hand stays cyan, feet stay on the floor, and the clip faces the same way as the hero model.");
        Write(report, log);
        Debug.Log(log.ToString());
        return failures == 0;
    }

    static void Write(string report, StringBuilder log)
    {
        string p = ReportPath(report);
        File.WriteAllText(p, log.ToString());
        Debug.Log("Wrote " + p);
    }
}
#endif
