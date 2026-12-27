using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Automates M3 scene integration (Animator Blend Tree, Hologram material, Role B M3 prefabs,
/// Raycaster, UI Manager, Audio) plus WebGL (GitHub Pages) and Desktop Release builds.
/// </summary>
public static class ShowroomM3Builder
{
    private const string ScenePath = "Assets/Showroom.unity";

    [MenuItem("CarShowroom/1. Integrate All M3 Features")]
    public static void IntegrateAllM3()
    {
        AssetDatabase.Refresh();

        // 1. Create HologramMat.mat
        Directory.CreateDirectory("Assets/Materials");
        Material holoMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/HologramMat.mat");
        if (holoMat == null)
        {
            Shader holoShader = Shader.Find("CarShowroom/HologramScanline");
            if (holoShader == null)
                Debug.LogError("HologramScanline shader not found!");
            else
            {
                holoMat = new Material(holoShader);
                AssetDatabase.CreateAsset(holoMat, "Assets/Materials/HologramMat.mat");
            }
        }

        // 2. Configure ShowroomGuide.fbx animations to loop & build Animator Blend Tree
        AnimatorController guideController = BuildGuideBlendTreeController();

        // 3. Open Showroom.unity
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // 4. Assign Role B Post-Processing Profile to Global Volume & enable FXAA on Main Camera
        VolumeProfile ppProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/RoleB/Profiles/ShowroomPostProcessProfile.asset");
        Volume globalVol = Object.FindFirstObjectByType<Volume>();
        if (globalVol != null && ppProfile != null)
        {
            globalVol.sharedProfile = ppProfile;
            EditorUtility.SetDirty(globalVol);
        }

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            var camData = mainCam.GetComponent<UniversalAdditionalCameraData>();
            if (camData != null)
            {
                camData.renderPostProcessing = true;
                camData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                EditorUtility.SetDirty(camData);
            }
        }

        // 5. Instantiate & cleanly arrange Role B M3 Prefabs (door placed inside real Right Wall entrance!)
        EnsurePrefab("ShowroomLighting", "Assets/RoleB/Prefabs/ShowroomLighting.prefab", Vector3.zero, Quaternion.identity);
        EnsurePrefab("AnimatedGlassDoor_Rig", "Assets/RoleB/Prefabs/AnimatedGlassDoor_Rig.prefab", new Vector3(7.82f, 0f, -1.2f), Quaternion.Euler(0f, 90f, 0f));
        EnsurePrefab("PhysicsBall", "Assets/RoleB/Prefabs/PhysicsBall.prefab", new Vector3(6.4f, 0.7f, -1.2f), Quaternion.identity);
        EnsurePrefab("StageDustParticles", "Assets/RoleB/Prefabs/StageDustParticles.prefab", new Vector3(0f, 0.25f, 0f), Quaternion.identity);

        // Cleanly arrange existing showroom objects for balanced composition
        GameObject floorObj = GameObject.Find("ShowroomFloor");
        if (floorObj != null)
        {
            floorObj.transform.position = new Vector3(0f, -0.01f, 0f);
            floorObj.transform.localScale = new Vector3(1.8f, 1f, 1.8f); // spans full 16x16m hall with zero grass gaps
        }
        GameObject animDisplay = GameObject.Find("AnimatedUV_Display");
        if (animDisplay != null)
        {
            animDisplay.transform.position = new Vector3(4.4f, 1.65f, 7.65f);
            animDisplay.transform.localScale = new Vector3(2.2f, 1.4f, 1f);
        }
        GameObject glassPanel = GameObject.Find("GlassPanel");
        if (glassPanel != null)
        {
            // Fit Role B's transparent GlassPanel cleanly inside the back panoramic showcase window!
            glassPanel.transform.position = new Vector3(0f, 2.8f, 7.96f);
            glassPanel.transform.rotation = Quaternion.identity;
            glassPanel.transform.localScale = new Vector3(8.7f, 2.95f, 0.08f);
        }
        GameObject badgeObj = GameObject.Find("FloatingBadge");
        if (badgeObj != null)
        {
            badgeObj.transform.position = new Vector3(-3.8f, 1.35f, -0.8f);
            badgeObj.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
        }
        if (mainCam != null)
        {
            // Start OUTSIDE on the showroom forecourt looking straight through the automatic glass entrance door into the showroom!
            mainCam.transform.position = new Vector3(11.6f, 1.85f, -1.2f);
            mainCam.transform.rotation = Quaternion.Euler(4f, -90f, 0f);

            // Add kinematic Rigidbody + SphereCollider so walking up to the door triggers GlassDoorTrigger.OnTriggerEnter!
            if (mainCam.GetComponent<Rigidbody>() == null)
            {
                var camRb = mainCam.gameObject.AddComponent<Rigidbody>();
                camRb.isKinematic = true;
                camRb.useGravity = false;
            }
            if (mainCam.GetComponent<SphereCollider>() == null)
            {
                var camCol = mainCam.gameObject.AddComponent<SphereCollider>();
                camCol.radius = 0.55f;
                camCol.isTrigger = true;
            }
        }

        // 6. Instantiate Rigged ShowroomGuide + Animator Blend Tree + Patrol
        GameObject existingGuide = GameObject.Find("ShowroomGuide");
        if (existingGuide != null) Object.DestroyImmediate(existingGuide);

        GameObject guideFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/XbotGuide.fbx");
        if (guideFbx != null)
        {
            GameObject guideObj = (GameObject)PrefabUtility.InstantiatePrefab(guideFbx);
            guideObj.name = "ShowroomGuide";
            guideObj.transform.position = new Vector3(-4.8f, 0f, -3.2f);
            guideObj.transform.localScale = Vector3.one;

            // Give Xbot a sleek tailored showroom concierge look (slate navy body + dark titanium joints)
            Shader urpLitGuide = Shader.Find("Universal Render Pipeline/Lit");
            Material guideSuitMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/GuideSuitMat.mat");
            if (guideSuitMat == null)
            {
                guideSuitMat = new Material(urpLitGuide);
                AssetDatabase.CreateAsset(guideSuitMat, "Assets/Materials/GuideSuitMat.mat");
            }
            guideSuitMat.SetColor("_BaseColor", new Color(0.18f, 0.24f, 0.36f, 1f));
            guideSuitMat.SetFloat("_Metallic", 0.25f);
            guideSuitMat.SetFloat("_Smoothness", 0.55f);
            EditorUtility.SetDirty(guideSuitMat);

            Material guideJointMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/GuideJointMat.mat");
            if (guideJointMat == null)
            {
                guideJointMat = new Material(urpLitGuide);
                AssetDatabase.CreateAsset(guideJointMat, "Assets/Materials/GuideJointMat.mat");
            }
            guideJointMat.SetColor("_BaseColor", new Color(0.08f, 0.10f, 0.14f, 1f));
            guideJointMat.SetFloat("_Metallic", 0.65f);
            guideJointMat.SetFloat("_Smoothness", 0.70f);
            EditorUtility.SetDirty(guideJointMat);

            foreach (Renderer gr in guideObj.GetComponentsInChildren<Renderer>())
            {
                if (gr.name.ToLower().Contains("joint")) gr.sharedMaterial = guideJointMat;
                else gr.sharedMaterial = guideSuitMat;
            }

            Animator anim = guideObj.GetComponentInChildren<Animator>();
            if (anim == null) anim = guideObj.AddComponent<Animator>();
            anim.runtimeAnimatorController = guideController;
            Avatar guideAvatar = AssetDatabase.LoadAllAssetsAtPath("Assets/Models/XbotGuide.fbx").OfType<Avatar>().FirstOrDefault();
            if (guideAvatar != null) anim.avatar = guideAvatar;
            anim.applyRootMotion = false;
            Debug.Log($"ShowroomGuide Animator wired! avatar={(anim.avatar != null ? anim.avatar.name : "NULL")} valid={(anim.avatar != null && anim.avatar.isValid)}");

            var patrol = guideObj.AddComponent<ShowroomGuidePatrol>();
            var rb = guideObj.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            var cap = guideObj.AddComponent<CapsuleCollider>();
            cap.center = new Vector3(0f, 0.9f, 0f);
            cap.height = 1.8f;
            cap.radius = 0.3f;

            SerializedObject patrolSO = new SerializedObject(patrol);
            patrolSO.FindProperty("animator").objectReferenceValue = anim;
            patrolSO.ApplyModifiedPropertiesWithoutUndo();
        }

        // 7. Place realistic Ferrari 458 inside Turntable -> CarRoot
        GameObject oldSportsCar = GameObject.Find("SportsCar");
        if (oldSportsCar != null) oldSportsCar.SetActive(false);

        GameObject carRoot = GameObject.Find("CarRoot");
        GameObject existingSuper = GameObject.Find("Supercar");
        if (existingSuper != null) Object.DestroyImmediate(existingSuper);

        GameObject supercarObj = null;
        GameObject supercarFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Ferrari458.fbx");
        if (supercarFbx != null && carRoot != null)
        {
            supercarObj = (GameObject)PrefabUtility.InstantiatePrefab(supercarFbx);
            supercarObj.name = "Supercar";
            supercarObj.transform.SetParent(carRoot.transform, false);
            supercarObj.transform.localPosition = Vector3.zero;
            // Pitch -90 deg so the glTF-converted Ferrari rests upright on all 4 wheels, facing showcase angle
            supercarObj.transform.localRotation = Quaternion.Euler(-90f, 135f, 0f);
            supercarObj.transform.localScale = Vector3.one * 0.88f;

            // Compute exact world bounds and rest the 4 tires pixel-perfectly on top of the turntable podium!
            Bounds carBounds = new Bounds();
            bool hasBounds = false;
            foreach (Renderer r in supercarObj.GetComponentsInChildren<Renderer>())
            {
                if (!hasBounds) { carBounds = r.bounds; hasBounds = true; }
                else carBounds.Encapsulate(r.bounds);
            }
            float podiumTopY = 0.25f;
            GameObject platObj = GameObject.Find("PlatformMesh");
            if (platObj != null && platObj.TryGetComponent<Renderer>(out var platR))
                podiumTopY = platR.bounds.max.y;
            if (hasBounds)
            {
                Vector3 p = supercarObj.transform.position;
                p.y += (podiumTopY - carBounds.min.y);
                supercarObj.transform.position = p;
                Debug.Log($"Ferrari placed! size={carBounds.size} minY={carBounds.min.y:F3} -> podiumTopY={podiumTopY:F3}");
            }

            var bc = supercarObj.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 0.65f, 0f);
            bc.size = new Vector3(2.0f, 1.25f, 4.5f);
        }

        // Keep all 4 Ferrari wheels firmly seated in their wheel arches (Turntable + FloatingBadge already demonstrate Quaternion rotation)
        TurntableController turnCtrlCheck = Object.FindFirstObjectByType<TurntableController>();
        if (turnCtrlCheck != null)
        {
            SerializedObject tSO = new SerializedObject(turnCtrlCheck);
            tSO.FindProperty("wheelHub").objectReferenceValue = null;
            tSO.FindProperty("wheelMesh").objectReferenceValue = null;
            tSO.ApplyModifiedPropertiesWithoutUndo();
        }

        // 8. Setup ShowroomAudio
        GameObject existingAudio = GameObject.Find("ShowroomAudio");
        if (existingAudio != null) Object.DestroyImmediate(existingAudio);
        GameObject audioObj = new GameObject("ShowroomAudio");
        AudioSource bgm = audioObj.AddComponent<AudioSource>();
        bgm.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ShowroomAmbient.wav");
        bgm.loop = true;
        bgm.playOnAwake = true;
        bgm.volume = 0.25f;

        AudioSource sfx = audioObj.AddComponent<AudioSource>();
        sfx.loop = false;
        sfx.playOnAwake = false;
        sfx.volume = 0.7f;

        // 9. Setup ShowroomManagers (ShowroomRaycaster + ShowroomUIManager)
        GameObject existingMgr = GameObject.Find("ShowroomManagers");
        if (existingMgr != null) Object.DestroyImmediate(existingMgr);
        GameObject mgrObj = new GameObject("ShowroomManagers");

        var raycaster = mgrObj.AddComponent<ShowroomRaycaster>();
        var uiMgr = mgrObj.AddComponent<ShowroomUIManager>();

        Material carPaintMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/CarPaintMat.mat");
        if (carPaintMat != null)
        {
            // Default metallic Rosso Corsa crimson red so both Ferrari body & paint sample sphere shine!
            carPaintMat.SetColor("_BaseColor", new Color(0.76f, 0.05f, 0.08f, 1f));
            carPaintMat.SetColor("_Color", new Color(0.76f, 0.05f, 0.08f, 1f));
            EditorUtility.SetDirty(carPaintMat);
        }
        AudioClip clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ClickSFX.wav");
        TurntableController turntable = Object.FindFirstObjectByType<TurntableController>();
        ShowroomCameraController camCtrl = Object.FindFirstObjectByType<ShowroomCameraController>();
        Light dirLight = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).FirstOrDefault(l => l.type == LightType.Directional);

        List<Renderer> paintRenderers = new List<Renderer>();
        GameObject badge = GameObject.Find("FloatingBadge");
        if (badge != null && badge.TryGetComponent<Renderer>(out var badgeRend))
            paintRenderers.Add(badgeRend);
        if (supercarObj != null)
        {
            // Assign realistic URP PBR materials to Ferrari 458 sub-parts so tires, glass, chrome, lights & interior pop
            Shader urpLitCar = Shader.Find("Universal Render Pipeline/Lit");
            Material MakeCarPartMat(string matName, Color col, float met, float smooth, Color? emit = null)
            {
                string path = $"Assets/Materials/Ferrari_{matName}.mat";
                Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null) { m = new Material(urpLitCar); AssetDatabase.CreateAsset(m, path); }
                m.SetColor("_BaseColor", col);
                m.SetFloat("_Metallic", met);
                m.SetFloat("_Smoothness", smooth);
                if (emit.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emit.Value); }
                EditorUtility.SetDirty(m);
                return m;
            }
            Material tireMat    = MakeCarPartMat("Tire",     new Color(0.06f, 0.06f, 0.07f, 1f), 0.05f, 0.22f);
            Material rimMat     = MakeCarPartMat("Rim",      new Color(0.78f, 0.80f, 0.84f, 1f), 0.92f, 0.86f);
            Material glassMat   = MakeCarPartMat("Glass",    new Color(0.05f, 0.08f, 0.12f, 1f), 0.15f, 0.96f);
            Material darkMat    = MakeCarPartMat("DarkTrim", new Color(0.09f, 0.09f, 0.10f, 1f), 0.20f, 0.40f);
            Material leatherMat = MakeCarPartMat("Leather",  new Color(0.18f, 0.13f, 0.10f, 1f), 0.05f, 0.35f);
            Material tailMat    = MakeCarPartMat("TailRed",  new Color(0.85f, 0.04f, 0.04f, 1f), 0.10f, 0.90f, new Color(1.0f, 0.08f, 0.04f) * 2.2f);
            Material headMat    = MakeCarPartMat("HeadLED",  new Color(0.95f, 0.98f, 1.0f, 1f),  0.10f, 0.95f, new Color(0.92f, 0.96f, 1.0f) * 2.8f);
            Material caliperMat = MakeCarPartMat("Caliper",  new Color(0.92f, 0.72f, 0.05f, 1f), 0.45f, 0.75f);

            foreach (Renderer r in supercarObj.GetComponentsInChildren<Renderer>())
            {
                string n = r.name.ToLower();
                if (n == "body" || n.Contains("supercarbody"))
                {
                    if (carPaintMat != null) r.sharedMaterial = carPaintMat;
                    paintRenderers.Add(r);
                }
                else if (n.Contains("tire")) r.sharedMaterial = tireMat;
                else if (n.Contains("rim") || n.Contains("wheel") || n.Contains("chrome") || n.Contains("metal") || n.Contains("nut")) r.sharedMaterial = rimMat;
                else if (n.Contains("glass")) r.sharedMaterial = glassMat;
                else if (n.Contains("lights_red")) r.sharedMaterial = tailMat;
                else if (n.Contains("led") || n == "lights") r.sharedMaterial = headMat;
                else if (n.Contains("yellow") || n.Contains("brake")) r.sharedMaterial = caliperMat;
                else if (n.Contains("leather")) r.sharedMaterial = leatherMat;
                else r.sharedMaterial = darkMat;
            }
        }

        SerializedObject raySO = new SerializedObject(raycaster);
        raySO.FindProperty("carPaintMaterial").objectReferenceValue = carPaintMat;
        raySO.FindProperty("hologramMaterial").objectReferenceValue = holoMat;
        raySO.FindProperty("turntable").objectReferenceValue = turntable;
        raySO.FindProperty("sfxSource").objectReferenceValue = sfx;
        raySO.FindProperty("clickClip").objectReferenceValue = clickClip;
        SerializedProperty rendProp = raySO.FindProperty("paintableRenderers");
        rendProp.arraySize = paintRenderers.Count;
        for (int i = 0; i < paintRenderers.Count; i++)
            rendProp.GetArrayElementAtIndex(i).objectReferenceValue = paintRenderers[i];
        raySO.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject uiSO = new SerializedObject(uiMgr);
        uiSO.FindProperty("cameraController").objectReferenceValue = camCtrl;
        uiSO.FindProperty("raycaster").objectReferenceValue = raycaster;
        uiSO.FindProperty("mainDirectionalLight").objectReferenceValue = dirLight;
        uiSO.FindProperty("postProcessVolume").objectReferenceValue = globalVol;
        uiSO.ApplyModifiedPropertiesWithoutUndo();

        // 9.5 Build Modern Enclosed Showroom Gallery Hall (walls, ceiling, neon LED strips, columns)
        BuildShowroomArchitecture();

        // 10. Register Showroom.unity in Build Settings and save
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("ShowroomM3Builder: IntegrateAllM3 completed successfully!");
    }

    private static void BuildShowroomArchitecture()
    {
        GameObject existing = GameObject.Find("ShowroomArchitecture");
        if (existing != null) Object.DestroyImmediate(existing);

        GameObject root = new GameObject("ShowroomArchitecture");

        // Create sleek dark architectural wall/ceiling material & glowing cyan/white LED material
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        Material wallMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/ShowroomWallMat.mat");
        if (wallMat == null)
        {
            wallMat = new Material(urpLit);
            AssetDatabase.CreateAsset(wallMat, "Assets/Materials/ShowroomWallMat.mat");
        }
        wallMat.SetColor("_BaseColor", new Color(0.24f, 0.27f, 0.33f, 1f));
        wallMat.SetFloat("_Metallic", 0.12f);
        wallMat.SetFloat("_Smoothness", 0.35f);
        EditorUtility.SetDirty(wallMat);

        Material trimMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/ShowroomTrimMat.mat");
        if (trimMat == null)
        {
            trimMat = new Material(urpLit);
            trimMat.SetColor("_BaseColor", new Color(0.16f, 0.20f, 0.27f, 1f));
            trimMat.SetFloat("_Metallic", 0.65f);
            trimMat.SetFloat("_Smoothness", 0.75f);
            AssetDatabase.CreateAsset(trimMat, "Assets/Materials/ShowroomTrimMat.mat");
        }

        Material neonCyan = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/NeonCyanLED.mat");
        if (neonCyan == null)
        {
            neonCyan = new Material(urpLit);
            neonCyan.SetColor("_BaseColor", new Color(0.2f, 0.9f, 1f, 1f));
            neonCyan.EnableKeyword("_EMISSION");
            neonCyan.SetColor("_EmissionColor", new Color(0.15f, 0.85f, 1.0f) * 2.6f);
            AssetDatabase.CreateAsset(neonCyan, "Assets/Materials/NeonCyanLED.mat");
        }

        Material ceilingLed = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/CeilingWhiteLED.mat");
        if (ceilingLed == null)
        {
            ceilingLed = new Material(urpLit);
            ceilingLed.SetColor("_BaseColor", Color.white);
            ceilingLed.EnableKeyword("_EMISSION");
            ceilingLed.SetColor("_EmissionColor", new Color(0.92f, 0.96f, 1.0f) * 2.2f);
            AssetDatabase.CreateAsset(ceilingLed, "Assets/Materials/CeilingWhiteLED.mat");
        }

        // Apply glowing cyan LED material to the procedural Bezier CeilingLEDTube
        GameObject procTube = GameObject.Find("CeilingLEDTube");
        if (procTube != null && procTube.TryGetComponent<MeshRenderer>(out var tubeRend))
            tubeRend.sharedMaterial = neonCyan;

        // Helper to spawn static showroom blocks
        void AddBox(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
        }

        // Modern 16m x 16m x 5.2m gallery hall
        AddBox("Wall_Left",        new Vector3(-8.0f, 2.6f, 0f),    new Vector3(0.3f, 5.2f, 16.2f), wallMat);
        // Right wall split around z = -1.2 to form a real 2.6m wide x 2.8m tall sliding glass entrance doorway!
        AddBox("Wall_Right_Front", new Vector3( 8.0f, 2.6f, -5.3f), new Vector3(0.3f, 5.2f, 5.6f),  wallMat);
        AddBox("Wall_Right_Back",  new Vector3( 8.0f, 2.6f,  4.1f), new Vector3(0.3f, 5.2f, 8.0f),  wallMat);
        AddBox("Wall_Right_Header",new Vector3( 8.0f, 4.0f, -1.2f), new Vector3(0.3f, 2.4f, 2.6f),  wallMat);
        // Metallic sliding door frame + overhead track rail + glowing cyan entrance sensor bar
        AddBox("DoorFrame_PostF",  new Vector3( 7.85f, 1.4f, -2.55f), new Vector3(0.28f, 2.85f, 0.14f), trimMat);
        AddBox("DoorFrame_PostB",  new Vector3( 7.85f, 1.4f,  0.15f), new Vector3(0.28f, 2.85f, 0.14f), trimMat);
        AddBox("DoorFrame_Rail",   new Vector3( 7.82f, 2.86f, -1.2f), new Vector3(0.32f, 0.16f, 3.4f),  trimMat);
        AddBox("DoorSensor_LED",   new Vector3( 7.66f, 2.86f, -1.2f), new Vector3(0.05f, 0.06f, 2.4f),  neonCyan);

        AddBox("Wall_Front",       new Vector3( 0f,   2.6f, -8.0f), new Vector3(16.2f, 5.2f, 0.3f), wallMat);
        // Back wall: lower plinth + left/right piers leaving a panoramic sunset showcase window in the middle
        AddBox("Wall_Back_Lower",  new Vector3( 0f,   0.7f,  8.0f), new Vector3(16.2f, 1.4f, 0.3f), wallMat);
        AddBox("Wall_Back_Upper",  new Vector3( 0f,   4.7f,  8.0f), new Vector3(16.2f, 1.0f, 0.3f), wallMat);
        AddBox("Wall_Back_PierL",  new Vector3(-6.2f, 2.6f,  8.0f), new Vector3(3.8f,  5.2f, 0.35f), wallMat);
        AddBox("Wall_Back_PierR",  new Vector3( 6.2f, 2.6f,  8.0f), new Vector3(3.8f,  5.2f, 0.35f), wallMat);
        AddBox("Ceiling_Main",     new Vector3( 0f,   5.2f,  0f),   new Vector3(16.4f, 0.25f, 16.4f), wallMat);

        // Enhance AnimatedGlassDoor_Rig's DoorPanel with a real aluminum perimeter frame, chrome handles & frosted band
        GameObject doorRig = GameObject.Find("AnimatedGlassDoor_Rig");
        if (doorRig != null)
        {
            if (PrefabUtility.IsPartOfPrefabInstance(doorRig))
                PrefabUtility.UnpackPrefabInstance(doorRig, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            Transform doorPanel = doorRig.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "DoorPanel");
            if (doorPanel != null)
            {
                // Size DoorPanel to cleanly fill the 2.5m x 2.7m entrance opening
                doorPanel.localPosition = new Vector3(0f, 1.35f, 0f);
                doorPanel.localScale = new Vector3(2.55f, 2.70f, 0.05f);

                // Clean previous custom frame children if re-running
                for (int i = doorPanel.childCount - 1; i >= 0; i--)
                {
                    if (doorPanel.GetChild(i).name.StartsWith("DoorLeaf_"))
                        Object.DestroyImmediate(doorPanel.GetChild(i).gameObject);
                }

                Material chromeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/DoorChromeMat.mat");
                if (chromeMat == null)
                {
                    chromeMat = new Material(urpLit);
                    AssetDatabase.CreateAsset(chromeMat, "Assets/Materials/DoorChromeMat.mat");
                }
                chromeMat.SetColor("_BaseColor", new Color(0.84f, 0.87f, 0.90f, 1f));
                chromeMat.SetFloat("_Metallic", 0.95f);
                chromeMat.SetFloat("_Smoothness", 0.88f);
                EditorUtility.SetDirty(chromeMat);

                void AddDoorPart(string pName, Vector3 lPos, Vector3 lScale, Material mat)
                {
                    GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    p.name = pName;
                    p.transform.SetParent(doorPanel, false);
                    p.transform.localPosition = lPos;
                    p.transform.localScale = lScale;
                    p.GetComponent<MeshRenderer>().sharedMaterial = mat;
                    Object.DestroyImmediate(p.GetComponent<Collider>());
                }

                // Brushed dark-aluminum perimeter stiles & rails (in DoorPanel's normalized local space -0.5..0.5)
                AddDoorPart("DoorLeaf_StileL",   new Vector3(-0.485f,  0.00f, 0f), new Vector3(0.035f, 1.00f, 1.4f), trimMat);
                AddDoorPart("DoorLeaf_StileR",   new Vector3( 0.485f,  0.00f, 0f), new Vector3(0.035f, 1.00f, 1.4f), trimMat);
                AddDoorPart("DoorLeaf_RailTop",  new Vector3( 0.00f,  0.482f, 0f), new Vector3(1.00f, 0.038f, 1.4f), trimMat);
                AddDoorPart("DoorLeaf_RailBot",  new Vector3( 0.00f, -0.475f, 0f), new Vector3(1.00f, 0.055f, 1.4f), trimMat);
                // Center horizontal mid-rail (signature luxury showroom sliding door look)
                AddDoorPart("DoorLeaf_MidBar",   new Vector3( 0.00f, -0.04f,  0f), new Vector3(0.96f, 0.022f, 1.3f), trimMat);
                // Brushed chrome vertical push/pull door handles on BOTH front & back faces
                AddDoorPart("DoorLeaf_HandleF",  new Vector3(-0.34f, -0.02f,  1.25f), new Vector3(0.018f, 0.28f, 0.85f), chromeMat);
                AddDoorPart("DoorLeaf_HandleB",  new Vector3(-0.34f, -0.02f, -1.25f), new Vector3(0.018f, 0.28f, 0.85f), chromeMat);
                AddDoorPart("DoorLeaf_MountFT",  new Vector3(-0.34f,  0.10f,  0.75f), new Vector3(0.016f, 0.016f, 1.2f), chromeMat);
                AddDoorPart("DoorLeaf_MountFB",  new Vector3(-0.34f, -0.14f,  0.75f), new Vector3(0.016f, 0.016f, 1.2f), chromeMat);
                AddDoorPart("DoorLeaf_MountBT",  new Vector3(-0.34f,  0.10f, -0.75f), new Vector3(0.016f, 0.016f, 1.2f), chromeMat);
                AddDoorPart("DoorLeaf_MountBB",  new Vector3(-0.34f, -0.14f, -0.75f), new Vector3(0.016f, 0.016f, 1.2f), chromeMat);
            }
        }

        // Sleek architectural columns & vertical neon accent strips
        float[] colX = { -7.75f, 7.75f };
        float[] colZ = { -4.5f, 0f, 4.5f };
        foreach (float x in colX)
        {
            foreach (float z in colZ)
            {
                AddBox($"Column_{x}_{z}", new Vector3(x, 2.6f, z), new Vector3(0.35f, 5.2f, 0.45f), trimMat);
                float insetX = x > 0 ? x - 0.19f : x + 0.19f;
                AddBox($"ColumnLED_{x}_{z}", new Vector3(insetX, 2.6f, z), new Vector3(0.04f, 4.6f, 0.06f), neonCyan);
            }
        }

        // Overhead recessed white LED studio light bars
        AddBox("CeilingLED_Bar_L", new Vector3(-3.2f, 5.05f, 0f), new Vector3(0.28f, 0.06f, 11.5f), ceilingLed);
        AddBox("CeilingLED_Bar_C", new Vector3( 0.0f, 5.05f, 0f), new Vector3(0.28f, 0.06f, 11.5f), ceilingLed);
        AddBox("CeilingLED_Bar_R", new Vector3( 3.2f, 5.05f, 0f), new Vector3(0.28f, 0.06f, 11.5f), ceilingLed);

        // Glowing cyan accent ring around the central podium base
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "PodiumNeonRing";
        ring.transform.SetParent(root.transform, false);
        ring.transform.localPosition = new Vector3(0f, 0.02f, 0f);
        ring.transform.localScale = new Vector3(4.35f, 0.025f, 4.35f);
        ring.GetComponent<MeshRenderer>().sharedMaterial = neonCyan;
        Object.DestroyImmediate(ring.GetComponent<Collider>());

        // Mini display pedestal under FloatingBadge paint sample sphere
        AddBox("PaintSampleStand", new Vector3(-3.8f, 0.42f, -0.8f), new Vector3(0.42f, 0.84f, 0.42f), trimMat);

        // Create crisp textured digital UI material (flip Y scale so text reads 100% upright!)
        Texture2D kioskTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/KioskUI.png");
        Material kioskUiMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/KioskScreenUIMat.mat");
        if (kioskUiMat == null)
        {
            kioskUiMat = new Material(urpLit);
            AssetDatabase.CreateAsset(kioskUiMat, "Assets/Materials/KioskScreenUIMat.mat");
        }
        kioskUiMat.SetColor("_BaseColor", Color.white);
        kioskUiMat.SetTexture("_BaseMap", kioskTex);
        kioskUiMat.SetTextureScale("_BaseMap", Vector2.one);
        kioskUiMat.SetTextureOffset("_BaseMap", Vector2.zero);
        kioskUiMat.EnableKeyword("_EMISSION");
        kioskUiMat.SetColor("_EmissionColor", Color.white * 1.15f);
        kioskUiMat.SetTexture("_EmissionMap", kioskTex);
        kioskUiMat.SetTextureScale("_EmissionMap", Vector2.one);
        kioskUiMat.SetTextureOffset("_EmissionMap", Vector2.zero);
        EditorUtility.SetDirty(kioskUiMat);

        // Keep Role B's PodiumKiosk screen cleanly glowing cyan-blue (its Blender UV is rotated 90 deg)
        Material roleBKioskMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/RoleB/Materials/M_Kiosk_Screen.mat");
        if (roleBKioskMat != null)
        {
            roleBKioskMat.SetTexture("_BaseMap", null);
            roleBKioskMat.SetTexture("_EmissionMap", null);
            roleBKioskMat.SetColor("_BaseColor", new Color(0.10f, 0.72f, 0.92f, 1f));
            roleBKioskMat.EnableKeyword("_EMISSION");
            roleBKioskMat.SetColor("_EmissionColor", new Color(0.10f, 0.75f, 0.95f) * 1.4f);
            EditorUtility.SetDirty(roleBKioskMat);
        }

        // Add upright digital UI screen overlay onto Role B's left PodiumKiosk so BOTH kiosks read cleanly!
        GameObject podiumKiosk = GameObject.Find("PodiumKiosk");
        if (podiumKiosk != null)
        {
            // Find the screen mesh renderer (its material is M_Kiosk_Screen or name contains screen/top)
            Renderer screenRend = podiumKiosk.GetComponentsInChildren<Renderer>()
                .FirstOrDefault(r => r.name.ToLower().Contains("screen") || (r.sharedMaterial != null && r.sharedMaterial.name.ToLower().Contains("screen")));
            if (screenRend == null)
                screenRend = podiumKiosk.GetComponentsInChildren<Renderer>().OrderByDescending(r => r.bounds.center.y).FirstOrDefault();

            if (screenRend != null)
            {
                Bounds b = screenRend.bounds;
                Debug.Log($"PodiumKiosk screen renderer: {screenRend.name} center={b.center} size={b.size} rot={screenRend.transform.eulerAngles}");
                GameObject lOverlay = GameObject.CreatePrimitive(PrimitiveType.Quad);
                lOverlay.name = "LeftKiosk_UIScreen";
                lOverlay.transform.SetParent(root.transform, false);
                // Place right in front of the glowing cyan screen facing the viewer (-Z / slightly toward showroom center)
                lOverlay.transform.position = new Vector3(b.center.x, b.center.y + 0.01f, b.min.z - 0.03f);
                lOverlay.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                lOverlay.transform.localScale = new Vector3(Mathf.Max(0.76f, b.size.x * 0.92f), Mathf.Max(0.48f, b.size.y * 0.90f), 1f);
                lOverlay.GetComponent<MeshRenderer>().sharedMaterial = kioskUiMat;
            }
        }

        // Sleek matching right-side info kiosk stand with upright digital display screen
        AddBox("RightKiosk_Base",   new Vector3(3.8f, 0.04f, -0.8f), new Vector3(0.75f, 0.08f, 0.55f), trimMat);
        AddBox("RightKiosk_Post",   new Vector3(3.8f, 0.52f, -0.8f), new Vector3(0.14f, 0.90f, 0.14f), trimMat);
        GameObject rFrame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rFrame.name = "RightKiosk_Frame";
        rFrame.transform.SetParent(root.transform, false);
        rFrame.transform.localPosition = new Vector3(3.8f, 1.04f, -0.8f);
        rFrame.transform.localRotation = Quaternion.Euler(35f, -25f, 0f);
        rFrame.transform.localScale = new Vector3(0.86f, 0.54f, 0.045f);
        rFrame.GetComponent<MeshRenderer>().sharedMaterial = trimMat;

        GameObject rScreen = GameObject.CreatePrimitive(PrimitiveType.Quad);
        rScreen.name = "RightKiosk_Screen";
        rScreen.transform.SetParent(rFrame.transform, false);
        rScreen.transform.localPosition = new Vector3(0f, 0f, -0.55f);
        rScreen.transform.localRotation = Quaternion.identity;
        rScreen.transform.localScale = new Vector3(0.92f, 0.90f, 1f);
        rScreen.GetComponent<MeshRenderer>().sharedMaterial = kioskUiMat;

        // --- MINI OPEN-WORLD EXTERIOR PLAZA OUTSIDE THE RIGHT ENTRANCE DOOR ---
        Material asphaltMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/ExteriorAsphaltMat.mat");
        if (asphaltMat == null)
        {
            asphaltMat = new Material(urpLit);
            asphaltMat.SetColor("_BaseColor", new Color(0.16f, 0.17f, 0.19f, 1f));
            asphaltMat.SetFloat("_Smoothness", 0.25f);
            AssetDatabase.CreateAsset(asphaltMat, "Assets/Materials/ExteriorAsphaltMat.mat");
        }
        Material sidewalkMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/ExteriorSidewalkMat.mat");
        if (sidewalkMat == null)
        {
            sidewalkMat = new Material(urpLit);
            sidewalkMat.SetColor("_BaseColor", new Color(0.36f, 0.38f, 0.42f, 1f));
            sidewalkMat.SetFloat("_Smoothness", 0.30f);
            AssetDatabase.CreateAsset(sidewalkMat, "Assets/Materials/ExteriorSidewalkMat.mat");
        }
        Material foliageMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/ExteriorFoliageMat.mat");
        if (foliageMat == null)
        {
            foliageMat = new Material(urpLit);
            foliageMat.SetColor("_BaseColor", new Color(0.14f, 0.38f, 0.18f, 1f));
            foliageMat.SetFloat("_Smoothness", 0.18f);
            AssetDatabase.CreateAsset(foliageMat, "Assets/Materials/ExteriorFoliageMat.mat");
        }

        // Exterior forecourt plaza, walkway & driveway road
        AddBox("Exterior_Plaza",      new Vector3(13.5f, -0.06f, 0f),    new Vector3(11.5f, 0.12f, 18.0f), sidewalkMat);
        AddBox("Exterior_Road",       new Vector3(17.5f, -0.08f, 0f),    new Vector3(6.0f,  0.10f, 34.0f), asphaltMat);
        AddBox("Exterior_WalkCarpet", new Vector3(10.8f,  0.01f, -1.2f), new Vector3(5.6f,  0.02f, 2.5f),  trimMat);

        // Sleek cantilevered entrance canopy over the right glass door with glowing cyan trim
        AddBox("Entrance_Canopy",     new Vector3(9.35f, 3.25f, -1.2f), new Vector3(2.8f, 0.16f, 4.2f), trimMat);
        AddBox("Entrance_CanopyLED",  new Vector3(10.72f, 3.25f, -1.2f), new Vector3(0.06f, 0.08f, 4.1f), neonCyan);

        // Glowing pathway bollards lining the entrance walkway
        foreach (float bx in new[] { 9.8f, 12.2f })
        {
            foreach (float bz in new[] { -2.8f, 0.4f })
            {
                AddBox($"Bollard_{bx}_{bz}",    new Vector3(bx, 0.40f, bz), new Vector3(0.14f, 0.80f, 0.14f), trimMat);
                AddBox($"BollardLED_{bx}_{bz}", new Vector3(bx, 0.76f, bz), new Vector3(0.16f, 0.10f, 0.16f), neonCyan);
            }
        }

        // Architectural planters & stylized trees flanking the exterior showroom facade
        foreach (float tz in new[] { -5.2f, 3.2f })
        {
            AddBox($"Planter_{tz}", new Vector3(9.6f, 0.30f, tz), new Vector3(1.2f, 0.60f, 1.2f), trimMat);
            AddBox($"Trunk_{tz}",   new Vector3(9.6f, 1.25f, tz), new Vector3(0.18f, 1.4f, 0.18f), asphaltMat);
            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = $"TreeCrown_{tz}";
            crown.transform.SetParent(root.transform, false);
            crown.transform.localPosition = new Vector3(9.6f, 2.35f, tz);
            crown.transform.localScale = new Vector3(1.5f, 1.7f, 1.5f);
            crown.GetComponent<MeshRenderer>().sharedMaterial = foliageMat;
        }

        // Hide the old grey cylinder wheel placeholder so only the supercar's real wheels show
        GameObject oldWheelHub2 = GameObject.Find("WheelHub_FL");
        if (oldWheelHub2 != null) oldWheelHub2.SetActive(false);

        // Two warm overhead studio fill point lights so walls, columns, and car look bright & crisp
        void AddFillLight(string lName, Vector3 lPos, Color lCol, float intensity, float range)
        {
            GameObject lObj = new GameObject(lName);
            lObj.transform.SetParent(root.transform, false);
            lObj.transform.localPosition = lPos;
            Light l = lObj.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = lCol;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
        }
        AddFillLight("StudioFill_Left",  new Vector3(-4.2f, 4.3f, -2.5f), new Color(0.95f, 0.97f, 1.0f), 14f, 18f);
        AddFillLight("StudioFill_Right", new Vector3( 4.2f, 4.3f, -2.5f), new Color(1.0f, 0.96f, 0.90f), 14f, 18f);

        AssetDatabase.SaveAssets();
    }

    private static void EnsurePrefab(string objName, string prefabPath, Vector3 pos, Quaternion rot)
    {
        GameObject existing = GameObject.Find(objName);
        if (existing != null)
        {
            existing.transform.position = pos;
            existing.transform.rotation = rot;
            return;
        }
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            Debug.LogWarning($"Prefab not found: {prefabPath}");
            return;
        }
        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.name = objName;
        inst.transform.position = pos;
        inst.transform.rotation = rot;
    }

    private static AnimatorController BuildGuideBlendTreeController()
    {
        string fbxPath = "Assets/Models/XbotGuide.fbx";
        ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if (importer != null)
        {
            // Use Humanoid + OptimizeGameObjects to flatten 65 Mixamo bones (prevents Firefox/Zen WebGL WASM stack overflow!)
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.optimizeGameObjects = true;
            importer.importAnimation = true;
            var clips = importer.defaultClipAnimations;
            for (int i = 0; i < clips.Length; i++)
            {
                clips[i].loopTime = true;
                clips[i].lockRootRotation = true;
                clips[i].lockRootHeightY = true;
                clips[i].lockRootPositionXZ = true;
                clips[i].keepOriginalOrientation = false;
                clips[i].keepOriginalPositionY = false;
                clips[i].keepOriginalPositionXZ = true;
                clips[i].heightFromFeet = true;
            }
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }

        Directory.CreateDirectory("Assets/Animations");
        string ctrlPath = "Assets/Animations/ShowroomGuide.controller";
        if (File.Exists(ctrlPath))
            AssetDatabase.DeleteAsset(ctrlPath);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

        var rootSM = controller.layers[0].stateMachine;
        AnimatorState blendState = controller.CreateBlendTreeInController("LocomotionBlendTree", out BlendTree blendTree, 0);
        blendTree.blendParameter = "Speed";
        blendTree.blendType = BlendTreeType.Simple1D;
        rootSM.defaultState = blendState;

        Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
        AnimationClip idleClip = subAssets.OfType<AnimationClip>().FirstOrDefault(c => c.name.ToLower().Contains("idle"));
        AnimationClip walkClip = subAssets.OfType<AnimationClip>().FirstOrDefault(c => c.name.ToLower().Contains("walk"));
        AnimationClip runClip  = subAssets.OfType<AnimationClip>().FirstOrDefault(c => c.name.ToLower().Contains("run"));

        if (idleClip != null) blendTree.AddChild(idleClip, 0.0f);
        if (walkClip != null) blendTree.AddChild(walkClip, 0.5f);
        if (runClip  != null) blendTree.AddChild(runClip,  1.0f);

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }

    [MenuItem("CarShowroom/2. Build WebGL (docs)")]
    public static void BuildWebGL()
    {
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;

        string outDir = "docs";
        if (Directory.Exists(Path.Combine(outDir, "Build"))) Directory.Delete(Path.Combine(outDir, "Build"), true);
        if (Directory.Exists(Path.Combine(outDir, "TemplateData"))) Directory.Delete(Path.Combine(outDir, "TemplateData"), true);
        if (File.Exists(Path.Combine(outDir, "index.html"))) File.Delete(Path.Combine(outDir, "index.html"));

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"WebGL Build FAILED: {report.summary.result}");
            EditorApplication.Exit(1);
        }
        Debug.Log($"WebGL Build SUCCEEDED! Size: {report.summary.totalSize} bytes");
    }

    [MenuItem("CarShowroom/3. Build macOS Desktop Release")]
    public static void BuildMacDesktop()
    {
        Directory.CreateDirectory("Builds");
        string outPath = "Builds/CarShowroom_macOS.app";
        if (Directory.Exists(outPath)) Directory.Delete(outPath, true);

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outPath,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"macOS Desktop Build FAILED: {report.summary.result}");
            EditorApplication.Exit(1);
        }
        Debug.Log($"macOS Desktop Build SUCCEEDED! Size: {report.summary.totalSize} bytes");
    }

    [MenuItem("CarShowroom/4. Capture Verification Views")]
    public static void CaptureVerificationViews()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 origPos = cam.transform.position;
        Quaternion origRot = cam.transform.rotation;

        void Snap(string path, Vector3 pos, Vector3 lookAt)
        {
            cam.transform.position = pos;
            cam.transform.LookAt(lookAt);
            RenderTexture rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        // Warm-up render so all URP textures/shaders are loaded before capturing
        Snap("/tmp/verify_warmup.png",     new Vector3( 0.5f, 2.2f, -6.2f), new Vector3( 0.0f, 1.0f,  0.5f));
        Snap("/tmp/verify_1_hall.png",     new Vector3( 0.5f, 2.2f, -6.2f), new Vector3( 0.0f, 1.0f,  0.5f));
        Snap("/tmp/verify_2_closeup.png",  new Vector3(-3.2f, 1.8f, -4.8f), new Vector3(-0.6f, 0.9f, -0.2f));
        Snap("/tmp/verify_3_exterior.png", new Vector3(11.6f, 1.85f,-1.2f), new Vector3( 0.0f, 1.2f, -1.2f));

        // Sample Xbot mid-walk animation to visually verify upright posture + leg stride!
        GameObject guide = GameObject.Find("ShowroomGuide");
        if (guide != null)
        {
            Animator gAnim = guide.GetComponentInChildren<Animator>();
            if (gAnim != null)
            {
                gAnim.SetFloat("Speed", 0.5f);
                gAnim.Update(0.35f);
            }
            Vector3 gp = guide.transform.position;
            Snap("/tmp/verify_4_xbot_walk.png", gp + new Vector3(2.4f, 1.3f, -2.2f), gp + new Vector3(0f, 0.9f, 0f));
        }

        cam.transform.position = origPos;
        cam.transform.rotation = origRot;
        Debug.Log("ShowroomM3Builder: Saved verification views to /tmp/verify_*.png");
    }
}
