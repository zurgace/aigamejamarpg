// Read-only Unity check for the hero parkour clips. Version 3.
// Copy this file to Assets/Editor/ValidateHeroHumanoid.cs.
// Put the clips in Assets/_Game/Characters/Protagonist/Animations/.
// The hero avatar source is Assets/_Game/Characters/Protagonist/protagonist_rigged_hairslot.fbx.
//
// Unity -batchmode -nographics -projectPath <project> \
//   -executeMethod ValidateHeroHumanoid.Run -logFile hero_humanoid_validation.log
// (do not pass -quit; the script exits with code 0 on pass and 1 on failure in batch mode)
//
// This script does not change any asset or importer setting. It reads the current
// import settings and reports problems. Import settings and sidecar events are
// applied by P0AnimationImportCheck.cs and ApplyAnimationEvents.cs.
//
// Checks per clip: file present, Humanoid import, avatar copied from the hero,
// avatar valid and Humanoid, clip is Humanoid motion, frame count, loop flag,
// sidecar present, sidecar events present on the imported clip at normalizedTime * clip.length seconds, and the sampled left hand
// stays on the hero's left side.
//
// Report: <project folder>/hero_humanoid_validation_report.txt

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ValidateHeroHumanoid
{
    const string HeroModel = "Assets/_Game/Characters/Protagonist/protagonist_rigged_hairslot.fbx";
    const string ClipFolder = "Assets/_Game/Characters/Protagonist/Animations";
    const string ReportName = "hero_humanoid_validation_report.txt";
    const int Samples = 16;
    // Left hand must stay at least this far (metres) toward the hero's left of the hips.
    const float MinLeftOffset = 0.0f;

    class ClipSpec
    {
        public string Name;
        public int Frames;
        public bool Loop;
        public ClipSpec(string name, int frames, bool loop) { Name = name; Frames = frames; Loop = loop; }
    }

    static readonly ClipSpec[] Clips =
    {
        new ClipSpec("Hero_WallRun", 21, true),
        new ClipSpec("Hero_WallJump", 25, false),
        new ClipSpec("Hero_CliffDive", 13, false),
        new ClipSpec("Hero_CliffDive_Loop", 17, true),
        new ClipSpec("Hero_SelfCatch", 31, false),
    };

    [Serializable] class EventData
    {
        public string name;
        public string functionName;
        public int frame;
        public float time;
        public float normalizedTime;
        public string stringParameter;
    }

    [Serializable] class Sidecar
    {
        public string clip;
        public int fps;
        public EventData[] events;
    }

    [MenuItem("Tools/Animation/Validate Hero Humanoid Clips")]
    public static void Run()
    {
        var report = new StringBuilder();
        int failures = 0;
        GameObject heroInstance = null;
        bool startedAnimationMode = false;
        report.AppendLine("Hero Humanoid validation (read-only)");
        report.AppendLine("Unity " + Application.unityVersion);
        report.AppendLine("Run at " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " local time ("
            + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " UTC)");
        report.AppendLine();

        // AnimationMode is global. If the Animation window (or anything else) is previewing,
        // do not run, so that preview is not ended by this check.
        if (AnimationMode.InAnimationMode())
        {
            failures++;
            report.AppendLine("FAIL animation mode is already active (for example an Animation window preview).");
            report.AppendLine("Stop the preview and run this check again. Nothing was sampled and the preview was left as it was.");
            Finish(report, ref failures);
            return;
        }

        try
        {
            var heroImporter = AssetImporter.GetAtPath(HeroModel) as ModelImporter;
            var heroAvatar = AssetDatabase.LoadAllAssetsAtPath(HeroModel).OfType<Avatar>().FirstOrDefault();
            bool heroOk = heroImporter != null
                && heroImporter.animationType == ModelImporterAnimationType.Human
                && heroAvatar != null && heroAvatar.isValid && heroAvatar.isHuman;
            report.AppendLine((heroOk ? "PASS " : "FAIL ") + "hero model " + HeroModel
                + ": importer=" + (heroImporter == null ? "missing" : heroImporter.animationType.ToString())
                + " avatar=" + (heroAvatar == null ? "missing" : ("valid=" + heroAvatar.isValid + " human=" + heroAvatar.isHuman)));
            if (!heroOk)
            {
                failures++;
                report.AppendLine("The hero model must already be imported as a valid Humanoid avatar. This script does not change it.");
            }
            else
            {
                var heroAsset = AssetDatabase.LoadAssetAtPath<GameObject>(HeroModel);
                heroInstance = UnityEngine.Object.Instantiate(heroAsset);
                heroInstance.name = "ValidateHeroHumanoid_TempHero";
                heroInstance.hideFlags = HideFlags.HideAndDontSave;
                heroInstance.transform.position = Vector3.zero;
                heroInstance.transform.rotation = Quaternion.identity;

                foreach (var spec in Clips)
                {
                    if (!CheckClip(spec, heroAvatar, heroInstance, report, ref startedAnimationMode))
                        failures++;
                }
            }
        }
        catch (Exception ex)
        {
            failures++;
            report.AppendLine("FAIL exception: " + ex);
        }
        finally
        {
            // Only stop animation mode if this run started it.
            try
            {
                if (startedAnimationMode && AnimationMode.InAnimationMode())
                    AnimationMode.StopAnimationMode();
            }
            catch (Exception ex)
            {
                failures++;
                report.AppendLine("FAIL could not stop animation mode: " + ex.Message);
            }
            try
            {
                if (heroInstance != null)
                    UnityEngine.Object.DestroyImmediate(heroInstance);
            }
            catch (Exception ex)
            {
                failures++;
                report.AppendLine("FAIL could not destroy the temporary hero: " + ex.Message);
            }
        }

        Finish(report, ref failures);
    }

    static string ProjectRoot() { return Directory.GetParent(Application.dataPath).FullName; }

    static void Finish(StringBuilder report, ref int failures)
    {
        report.AppendLine();
        report.AppendLine(failures == 0 ? "RESULT: PASS" : "RESULT: FAIL (" + failures + " failed)");

        string reportPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, ReportName);
        try
        {
            File.WriteAllText(reportPath, report.ToString());
        }
        catch (Exception ex)
        {
            failures++;
            Debug.LogError("Could not write report " + reportPath + ": " + ex.Message);
        }

        if (failures == 0) Debug.Log(report.ToString() + "\nReport: " + reportPath);
        else Debug.LogError(report.ToString() + "\nReport: " + reportPath);

        if (Application.isBatchMode)
            EditorApplication.Exit(failures == 0 ? 0 : 1);
    }

    static bool CheckClip(ClipSpec spec, Avatar heroAvatar, GameObject hero, StringBuilder report, ref bool startedAnimationMode)
    {
        string path = ClipFolder + "/" + spec.Name + ".fbx";
        var problems = new List<string>();
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
        {
            report.AppendLine("FAIL " + spec.Name + ": missing clip " + path);
            return false;
        }

        if (importer.animationType != ModelImporterAnimationType.Human)
            problems.Add("animationType is " + importer.animationType + ", expected Human");
        if (importer.avatarSetup == ModelImporterAvatarSetup.CopyFromOther && importer.sourceAvatar != heroAvatar)
            problems.Add("sourceAvatar is not the hero avatar");
        if (importer.avatarSetup == ModelImporterAvatarSetup.NoAvatar)
            problems.Add("avatarSetup is NoAvatar");

        var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .FirstOrDefault(c => !c.name.StartsWith("__preview__"));
        if (clip == null)
        {
            report.AppendLine("FAIL " + spec.Name + ": no AnimationClip in " + path);
            return false;
        }

        if (!clip.isHumanMotion) problems.Add("clip is not Humanoid motion");
        int frames = Mathf.RoundToInt(clip.length * clip.frameRate) + 1;
        if (frames != spec.Frames) problems.Add("frames " + frames + ", expected " + spec.Frames);
        if (clip.isLooping != spec.Loop) problems.Add("loop " + clip.isLooping + ", expected " + spec.Loop);

        // Sidecar events: compare, never write.
        // Sidecar path on disk, resolved from the project root (the parent of Application.dataPath).
        string sidecarRel = Path.ChangeExtension(path, null) + ".events.json";
        string sidecarPath = Path.Combine(ProjectRoot(), sidecarRel);
        int expectedEvents = -1;
        if (!File.Exists(sidecarPath))
        {
            problems.Add("missing sidecar " + sidecarRel + "; events cannot be checked");
        }
        else
        {
            var data = JsonUtility.FromJson<Sidecar>(File.ReadAllText(sidecarPath));
            if (data == null)
            {
                problems.Add("sidecar " + sidecarRel + " could not be parsed");
            }
            else
            {
                if (!string.IsNullOrEmpty(data.clip) && data.clip != spec.Name)
                    problems.Add("sidecar clip is " + data.clip + ", expected " + spec.Name);
                if (data.fps != 0 && data.fps != 30)
                    problems.Add("sidecar fps " + data.fps + ", expected 30");
                var wanted = data.events ?? new EventData[0];
                expectedEvents = wanted.Length;
                var have = clip.events;
                if (have.Length != wanted.Length)
                    problems.Add("events on clip " + have.Length + ", sidecar " + wanted.Length);
                // AnimationEvent.time on an imported clip is in seconds. The sidecar stores normalizedTime
                // (0..1), so the expected time in seconds is normalizedTime * clip.length.
                float length = clip.length;
                if (length <= 0f && wanted.Length > 0)
                    problems.Add("clip length is 0; event times cannot be checked");
                var used = new bool[have.Length];
                foreach (var e in wanted)
                {
                    string fn = string.IsNullOrEmpty(e.functionName) ? e.name : e.functionName;
                    float expectedSeconds = e.normalizedTime * length;
                    int match = -1;
                    for (int i = 0; i < have.Length; i++)
                    {
                        if (used[i] || have[i].functionName != fn) continue;
                        if (Mathf.Abs(have[i].time - expectedSeconds) < 0.002f) { match = i; break; }
                    }
                    if (match < 0)
                    {
                        problems.Add("missing event " + fn + " at normalizedTime "
                            + e.normalizedTime.ToString("0.######", CultureInfo.InvariantCulture)
                            + " (" + expectedSeconds.ToString("0.######", CultureInfo.InvariantCulture) + " s of "
                            + length.ToString("0.######", CultureInfo.InvariantCulture) + " s)");
                        continue;
                    }
                    used[match] = true;
                    if (!string.IsNullOrEmpty(e.stringParameter) && (have[match].stringParameter ?? "") != e.stringParameter)
                        problems.Add("event " + fn + " at " + expectedSeconds.ToString("0.######", CultureInfo.InvariantCulture)
                            + " s has stringParameter '" + have[match].stringParameter + "', sidecar '" + e.stringParameter + "'");
                }
            }
        }

        // Left-hand check: sample the clip on the hero and compare LeftHand with the hips.
        string leftInfo;
        CheckLeftHand(clip, hero, problems, ref startedAnimationMode, out leftInfo);

        bool ok = problems.Count == 0;
        report.AppendLine((ok ? "PASS " : "FAIL ") + spec.Name
            + ": frames=" + frames + "/" + spec.Frames
            + " fps=" + clip.frameRate.ToString("0.###", CultureInfo.InvariantCulture)
            + " humanMotion=" + clip.isHumanMotion
            + " loop=" + clip.isLooping
            + " length=" + clip.length.ToString("0.###", CultureInfo.InvariantCulture) + " s"
            + " events=" + clip.events.Length + (expectedEvents >= 0 ? "/" + expectedEvents : " (no sidecar)")
            + "; " + leftInfo);
        foreach (var p in problems) report.AppendLine("    - " + p);
        return ok;
    }

    static bool CheckLeftHand(AnimationClip clip, GameObject hero, List<string> problems, ref bool startedAnimationMode, out string info)
    {
        var animator = hero.GetComponent<Animator>();
        if (animator == null) animator = hero.AddComponent<Animator>();
        if (animator.avatar == null || !animator.avatar.isHuman)
        {
            var avatar = AssetDatabase.LoadAllAssetsAtPath(HeroModel).OfType<Avatar>().FirstOrDefault();
            animator.avatar = avatar;
        }
        Transform leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        Transform leftLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
        Transform rightLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
        if (leftHand == null || hips == null || leftLeg == null || rightLeg == null)
        {
            info = "left-hand check skipped: hero Humanoid bones not found";
            problems.Add(info);
            return false;
        }

        float minOffset = float.MaxValue;
        float minTime = 0f;
        AnimationMode.StartAnimationMode();
        startedAnimationMode = true;
        try
        {
            for (int i = 0; i <= Samples; i++)
            {
                float t = clip.length * i / Samples;
                AnimationMode.BeginSampling();
                try
                {
                    AnimationMode.SampleAnimationClip(hero, clip, t);
                }
                finally
                {
                    AnimationMode.EndSampling();
                }

                // Hero's left direction from the hip line, flattened, so body yaw does not matter.
                Vector3 left = leftLeg.position - rightLeg.position;
                left.y = 0f;
                if (left.sqrMagnitude < 1e-8f) left = -hero.transform.right;
                left.Normalize();
                Vector3 d = leftHand.position - hips.position;
                d.y = 0f;
                float offset = Vector3.Dot(d, left);
                if (float.IsNaN(offset) || float.IsInfinity(offset))
                {
                    problems.Add("left-hand offset is not finite at " + t.ToString("0.000", CultureInfo.InvariantCulture) + " s");
                    break;
                }
                if (offset < minOffset) { minOffset = offset; minTime = t; }
            }
        }
        finally
        {
            AnimationMode.StopAnimationMode();
            startedAnimationMode = false;
        }

        info = "leftHand min left offset " + minOffset.ToString("0.000", CultureInfo.InvariantCulture)
            + " m at " + minTime.ToString("0.000", CultureInfo.InvariantCulture) + " s";
        if (minOffset < MinLeftOffset)
        {
            problems.Add("LeftHand crosses to the hero's right: " + info);
            return false;
        }
        return true;
    }
}
