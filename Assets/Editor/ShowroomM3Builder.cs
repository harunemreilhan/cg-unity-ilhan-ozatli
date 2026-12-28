using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor menu "CarShowroom": bake the lighting and build the project.
/// This file is not part of the running application.
/// </summary>
public static class ShowroomM3Builder
{
    private const string ScenePath = "Assets/Showroom.unity";

    [MenuItem("CarShowroom/1. Bake Lighting")]
    public static void BakeLighting()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath);

        // Mixed light: direct light stays real-time, bounced light is stored in the lightmap
        foreach (string lightName in new[] { "StudioFill_Left", "StudioFill_Right" })
            GameObject.Find(lightName).GetComponent<Light>().lightmapBakeType = LightmapBakeType.Mixed;

        // Only objects that never move can use a lightmap
        foreach (Renderer wall in GameObject.Find("ShowroomArchitecture").GetComponentsInChildren<Renderer>())
            GameObjectUtility.SetStaticEditorFlags(wall.gameObject,
                StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic |
                StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);

        Lightmapping.lightingSettings =
            AssetDatabase.LoadAssetAtPath<LightingSettings>("Assets/New Lighting Settings.lighting");
        bool baked = Lightmapping.Bake();
        EditorSceneManager.SaveScene(scene);

        Debug.Log($"Bake finished: {baked}, lightmaps: {LightmapSettings.lightmaps.Length}");
    }

    [MenuItem("CarShowroom/2. Build WebGL (docs)")]
    public static void BuildWebGL()
    {
        // GitHub Pages needs Gzip together with the decompression fallback
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        // docs/index.html adds a version number to the file names: change it after a new build
        Build(BuildTarget.WebGL, "docs");
    }

    [MenuItem("CarShowroom/3. Build macOS")]
    public static void BuildMacDesktop()
    {
        Directory.CreateDirectory("Builds");
        Build(BuildTarget.StandaloneOSX, "Builds/CarShowroom_macOS.app");
    }

    private static void Build(BuildTarget target, string path)
    {
        BuildReport report = BuildPipeline.BuildPlayer(new[] { ScenePath }, path, target, BuildOptions.None);
        Debug.Log($"{target} build: {report.summary.result}, {report.summary.totalSize / 1000000} MB");
    }
}
