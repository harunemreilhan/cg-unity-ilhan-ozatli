# Role B M3 handoff

Branch: feature/cagri-m3
Test scene: Assets/RoleB/Scenes/RoleB_M3Test.unity
Do not replace Assets/Showroom.unity with the test scene.

## Assets
- ShowroomLighting.prefab: two realtime point lights and two realtime spot lights; spot soft shadows. Main Directional Light in test scene is Mixed.
- Pipeline shadow bias: depth 0.1, normal 0.5 in existing PC_RPAsset. Check contact shadows again after main-scene integration.
- Reflection probe: realtime, On Awake, Individual Faces, 128 resolution, Box Projection, size 12/6/12. This is a one-time environment capture, not a continuously updated mirror.
- Eight baked light probes around the stage; lighting data and lightmaps are in the RoleB_M3Test scene folder. Probe data must be baked again in the final main scene after integration.
- ShowroomPostProcessProfile.asset: ACES, Bloom 0.3/threshold 1/scatter 0.5, Vignette. Main Camera requires Post Processing and FXAA enabled.
- AnimatedGlassDoor_Rig.prefab: Animation-window Position.x keys from 0 to 1.8 at frames 0/60, S-shaped easing. Animator IsOpen bool, Closed default state, opening clip and return blend.
- GlassDoorTrigger.cs: Rigidbody colliders entering/exiting control IsOpen; multiple visitors tracked independently.
- PhysicsBall.prefab: gravity and collision logging; Space applies an upward/backward impulse. Click Game view for keyboard focus. Restart Play to reset the ball.
- StageDustParticles.prefab: lifetime 6, speed 0.08, size 0.12, alpha 150/255, emission 10/s, max 80, World simulation, Box 5/0.5/5; collision/triggers disabled.
- ShowroomGuide: Mixamo Big Vegas, Happy Idle/Walking/Running, Humanoid shared Avatar. Chest=Spine1, UpperChest=Spine2, enforced T pose. All clips loop and root transforms bake into pose.
- ShowroomGuide.controller: 1D Speed Blend Tree thresholds 0/1/2.
- ShowroomGuidePatrol.cs: start (3,0,-3), perimeter route to (3,0,3),(-3,0,3),(-3,0,-3); wait 2 seconds at corners; alternating walking/running; script movement and quaternion turning use deltaTime; root motion disabled. This is a fixed visual patrol, not NavMesh obstacle avoidance.

## Confirmed by live user tests
- Door opened/closed via Animator and physics trigger.
- Ball fell under gravity, Space impulse moved it, trigger exit closed door.
- Particle effect visible in Game view.
- Idle/Walk/Run individually played; patrol and corner idles worked.

## Final Editor validation (27 December 2026)
- Finalizer compiled and ran successfully in Unity 6000.6.6f1.
- Created ShowroomGuide.prefab and ShowroomPostProcess.prefab.
- Moved Lighting Settings into Assets/RoleB/Profiles, retaining its GUID.
- Saved the test scene and particle prefab; removed the unused empty GameObject (1).
- ROLEB_CHECK_OK confirmed a valid Humanoid Avatar, three clips, patrol component and eight baked probes.
- Play-mode smoke check showed the character in Game view and logged the ball collision with ShowroomFloor. Console showed zero errors and zero warnings. Play mode was stopped after testing.

## Outstanding checks and content
- Door audio installed from user-provided Kenney Sci-fi Sounds pack: doorOpen_000.ogg and doorClose_000.ogg (CC0), with the original license in Assets/RoleB/Audio. ROLEB_AUDIO_OK confirmed the clips and 3D AudioSource saved to AnimatedGlassDoor_Rig.prefab and the test scene. Source settings: volume 0.6, linear rolloff 2–20 units, Play On Awake off. Opening plays on the first Rigidbody visitor; closing plays when the last visitor leaves. Play-mode smoke test completed without runtime errors, including Space impulse. Audible output was not independently verified because system audio capture is unavailable in this session; listen once locally with normal system volume.
- Final main-scene integration, WebGL performance >=30 FPS, release, video, slides and whole-project rubric review remain team tasks.

## Sources and disclosure
- Door sound effects: Kenney, Sci-fi Sounds 1.0, https://kenney.nl/assets/sci-fi-sounds — CC0. These are sound effects, not music.
- Big Vegas and animations: https://www.mixamo.com/
- Adobe Mixamo usage FAQ: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html
- Mixamo is royalty-free under Adobe terms; it is not CC0. Retain the applicable source/license information in the final README.
- Existing ambientCG, Kenney and Poly Haven credits remain in ROLEB_HANDOFF.txt.
- AI assistance: ChatGPT helped with C# scripts, troubleshooting, setup guidance and handoff notes. Team members should review and be able to explain all submitted code.
