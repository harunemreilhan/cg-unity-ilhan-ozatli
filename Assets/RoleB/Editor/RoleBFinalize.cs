using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class RoleBFinalize
{
    [MenuItem("Tools/Role B/Install Door Audio")]
    public static void InstallDoorAudio()
    {
        var scene = EditorSceneManager.OpenScene("Assets/RoleB/Scenes/RoleB_M3Test.unity");
        var trigger = UnityEngine.Object.FindAnyObjectByType<GlassDoorTrigger>();
        if (trigger == null) throw new Exception("Door trigger is missing");
        var opening = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/RoleB/Audio/doorOpen_000.ogg");
        var closing = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/RoleB/Audio/doorClose_000.ogg");
        if (opening == null || closing == null) throw new Exception("Door audio clips are missing");
        var source = trigger.GetComponent<AudioSource>();
        if (source == null) source = trigger.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.volume = 0.6f;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 2f;
        source.maxDistance = 20f;
        trigger.doorAudio = source;
        trigger.openSound = opening;
        trigger.closeSound = closing;
        EditorUtility.SetDirty(trigger);
        PrefabUtility.ApplyPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(trigger.gameObject), InteractionMode.AutomatedAction);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("ROLEB_AUDIO_OK: Kenney CC0 opening/closing clips assigned; 3D audio saved to door prefab and scene");
    }

    [MenuItem("Tools/Role B/Finalize M3 Assets")]
    public static void Run()
    {
        try
        {
            var scene = EditorSceneManager.OpenScene("Assets/RoleB/Scenes/RoleB_M3Test.unity");
            var guide = GameObject.Find("ShowroomGuide");
            if (guide == null) throw new Exception("ShowroomGuide is missing");
            var animator = guide.GetComponent<Animator>();
            if (animator == null || animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
                throw new Exception("Guide Humanoid Avatar is invalid");
            animator.applyRootMotion = false;
            if (animator.runtimeAnimatorController == null || animator.runtimeAnimatorController.animationClips.Length != 3)
                throw new Exception("Guide must have three animation clips");
            if (guide.GetComponent<ShowroomGuidePatrol>() == null)
                throw new Exception("Guide patrol is missing");
            guide.transform.position = new Vector3(3, 0, -3);
            PrefabUtility.SaveAsPrefabAssetAndConnect(guide, "Assets/RoleB/Prefabs/ShowroomGuide.prefab", InteractionMode.AutomatedAction);

            var dust = GameObject.Find("StageDustParticles");
            var particles = dust.GetComponent<ParticleSystem>();
            dust.transform.position = new Vector3(0, 1.2f, 0);
            var main = particles.main;
            main.startDelay = 0;
            main.startLifetime = 6;
            main.startSpeed = 0.08f;
            main.startSize = 0.12f;
            main.startColor = new Color(0.6f, 0.95f, 1f, 150f / 255f);
            main.maxParticles = 80;
            var emission = particles.emission;
            emission.rateOverTime = 10;
            PrefabUtility.ApplyPrefabInstance(dust, InteractionMode.AutomatedAction);

            var volume = GameObject.Find("Global Volume");
            if (volume.GetComponent<Volume>().sharedProfile == null)
                throw new Exception("Post-process profile is missing");
            PrefabUtility.SaveAsPrefabAsset(volume, "Assets/RoleB/Prefabs/ShowroomPostProcess.prefab");

            const string oldSettings = "Assets/New Lighting Settings.lighting";
            if (AssetDatabase.LoadAssetAtPath<LightingSettings>(oldSettings) != null)
            {
                string error = AssetDatabase.MoveAsset(oldSettings, "Assets/RoleB/Profiles/ShowroomLightingSettings.lighting");
                if (!string.IsNullOrEmpty(error)) throw new Exception(error);
            }
            var empty = GameObject.Find("GameObject (1)");
            if (empty != null && empty.transform.childCount == 0 && empty.GetComponents<Component>().Length == 1)
                UnityEngine.Object.DestroyImmediate(empty);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            int probes = LightmapSettings.lightProbes == null ? 0 : LightmapSettings.lightProbes.bakedProbes.Length;
            if (probes < 8) throw new Exception("Baked light probe data is missing");
            Debug.Log("ROLEB_CHECK_OK: Humanoid Avatar, 3 clips, patrol, guide prefab, post-process prefab, particles, baked probes=" + probes);
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            if (Application.isBatchMode) EditorApplication.Exit(1);
            else throw;
        }
    }
}
