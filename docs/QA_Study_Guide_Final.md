# Final Presentation & Q&A Study Guide — Interactive 3D Car Showroom

**Team:** Harun Emre Ilhan (`1008182`) & Muhammet Cagri Ozatli (`1006792`)  
**Course:** Computer Graphics · Winter Semester 2026/27 (IBU)  
**Repository:** `https://github.com/harunemreilhan/cg-unity-ilhan-ozatli`

---

## 3.1 Transformations
**Files:** `Assets/Scripts/TurntableController.cs`, `Assets/Scripts/ShowroomCameraController.cs`
1. **Local vs. World Space:** 4-level hierarchy `Turntable (Scale 1,1,1) → CarRoot → WheelHub_FL → Wheel_FL`. `Turntable` rotates in world Y, `WheelHub_FL` steers in local Y, `Wheel_FL` spins in local Y. World matrix: $M_{\text{world}} = M_{\text{Turntable}} \times M_{\text{CarRoot}} \times M_{\text{WheelHub}} \times M_{\text{Wheel}}$.
2. **`Time.deltaTime` Move + Rotate + Scale:** `FloatingBadge` hovers vertically (`Mathf.Sin`), spins with `Quaternion.AngleAxis`, and pulses `localScale` frame-rate independently.
3. **Why Quaternions (Gimbal Lock):** Euler rotations lose 1 degree of freedom at $\pm 90^\circ$ (gimbal lock) and interpolate unevenly. `Quaternion.AngleAxis`, `LookRotation`, and `Slerp` give shortest-path, constant-speed rotations without gimbal lock.
4. **Perspective vs. Orthographic:** Perspective uses a frustum (distant objects shrink); Orthographic uses parallel projection (constant size for blueprint inspection). Toggled via **`P`**.
5. **MVP Chain:** **Model** (local → world via hierarchy) → **View** (world → camera space, $M_{\text{cam}}^{-1}$) → **Projection** (camera → clip space `[-1,1]`). Executed on GPU by `GetVertexPositionInputs(IN.positionOS.xyz)`.

## 3.2 Modeling
**Files:** `Sources/Blender/PodiumKiosk.blend`, `Sources/Blender/ShowroomGuide.blend`, `Assets/Scripts/BezierCurve.cs`, `Assets/Scripts/ProceduralTubeMesh.cs`
6. **De Casteljau Bézier:** `EvaluateLocal(t)` repeatedly linearly interpolates (`Vector3.Lerp`) adjacent control points level by level until 1 point remains on the curve. Powers both `CameraRail` (`C` key) and `CeilingLEDTube`.
7. **Procedural `Mesh` API:** `ProceduralTubeMesh.cs` builds an orthonormal ring frame (`Binormal = Cross(refUp, T)`, `Normal = Cross(T, B)`), populates `vertices`, outward `normals`, seamless `uv` (`radialSegments + 1`), and clockwise outward `triangles` (`(a,b,c)`, `(b,d,c)`).
8. **Blender Models:** `PodiumKiosk.blend` (UV-unwrapped podium & kiosk) and `ShowroomGuide.blend` (rigged humanoid). `SportsCar.prefab` is a credited CC0 secondary asset from Kenney.

## 3.3 Texture Mapping
**Files:** `M_Floor_PBR.mat`, `M_Podium_PBR.mat`, `M_Showroom_Sky.mat`, `UVScroller.cs`, `ProceduralStripes.cs`
9. **PBR Maps:** Albedo, OpenGL Normal (`NormalGL`), and packed Metallic/Smoothness (`R = metallic`, `A = 1 - roughness`) from ambientCG (CC0).
10. **Animated UV & Procedural Texture:** `ProceduralStripes.cs` builds a 256×256 `Texture2D` via `SetPixel` + `Apply`; `UVScroller.cs` offsets `_BaseMap` every frame with `Mathf.Repeat`.
11. **Trilinear Filtering & Mipmaps:** Mipmaps prevent shimmering/aliasing at distance/grazing angles; Trilinear smoothly blends between adjacent mip levels.

## 3.4 Shading
**Files:** `Assets/Shaders/CarPaintBlinnPhong.shader`, `Assets/Shaders/HologramScanline.shader`
12. **`CarPaintBlinnPhong.shader` (Shader 1):** Per-pixel URP HLSL lighting: `ambient + diffuse + specular + rim`.
    - **Lambert Diffuse:** `albedo * lightColor * saturate(dot(N, L))`
    - **Blinn-Phong Specular:** `H = normalize(L + V)`, `pow(saturate(dot(N, H)), _Shininess) * step(0.001, NdotL)`
    - **Fresnel Rim:** `pow(1 - saturate(dot(N, V)), _FresnelPower)`
    - Includes `UsePass "Universal Render Pipeline/Lit/ShadowCaster"` for shadows.
13. **`HologramScanline.shader` (Shader 2):** Transparent URP HLSL (`Blend SrcAlpha OneMinusSrcAlpha`, `ZWrite Off`) combining Fresnel edge glow, animated world-space horizontal scanlines (`sin(positionWS.y * freq - _Time.y * speed)`), and pulse. Toggled via **`H`** or clicking the car/sphere.

## 3.5 Rendering
**Files:** `ShowroomLighting.prefab`, `ShowroomPostProcessProfile.asset`, `ShowroomRaycaster.cs`, `ShowroomUIManager.cs`
14. **Lights, Shadows, Probes, Post-Processing:** Directional + Point + Spot lights with tuned shadow bias (no acne/Peter Panning); baked Lightmaps + Reflection Probes; Linear color space; FXAA + ACES Tonemapping + Bloom + Vignette.
15. **Raycasting (`Physics.Raycast`):** `ShowroomRaycaster.cs` casts `Camera.main.ScreenPointToRay(mousePos)` on left click to toggle Blinn-Phong ↔ Hologram, cycle paint colors, or launch `PhysicsBall`.
16. **Bonus `[B]` Debug Menu (`F1`):** Live FPS counter + runtime Shadows ON/OFF and Post-Processing ON/OFF toggles.

## 3.6 Animation & Simulation
**Files:** `SlidingDoor_Open.anim`, `ShowroomGuide.controller`, `ShowroomGuidePatrol.cs`, `GlassDoorTrigger.cs`, `ShowroomPhysicsDemo.cs`, `StageDustParticles.prefab`
17. **Keyframe Animation:** `SlidingDoor_Open.anim` uses non-linear ease-in/ease-out curves on `AnimatedGlassDoor_Rig`.
18. **Rigged Character + Blend Tree:** `ShowroomGuide.fbx` (7-bone Armature + `SkinnedMeshRenderer`) with `Idle/Walk/Run` clips blended by `Speed` (`0 → 0.5 → 1.0`) in a 1D Blend Tree (`ShowroomGuide.controller`), driven by `ShowroomGuidePatrol.cs`.
19. **Physics & Particles:** Dynamic `Rigidbody` `PhysicsBall` (`Space`/click applies `Impulse`), fires `OnCollisionEnter` and opens the glass door via `GlassDoorTrigger.OnTriggerEnter`. `StageDustParticles.prefab` renders ambient spotlight dust.

## 3.7 Interaction & Application
**Files:** `ShowroomUIManager.cs`, `Assets/Audio/ShowroomAmbient.wav`, `ClickSFX.wav`
20. **Input, Menu UI, Audio:** New Unity Input System (`Keyboard.current`, `Mouse.current`); Start Screen with controls + `Esc` Pause Menu (Resume, Restart, Quit); looping ambient lounge WAV + click SFX WAV.
