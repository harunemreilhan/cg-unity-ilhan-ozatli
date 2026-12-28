# Interactive 3D Car Showroom

**Course:** Computer Graphics · Winter Semester 2026/27 (International Balkan University)  
**Lecturer:** Asst. Amra Abazi  
**Project Type:** Interactive Application / Scene  

### Team Members
- **Harun Emre Ilhan** — `1008182`
- **Muhammet Cagri Ozatli** — `1006792`

---

## Links
- **Live WebGL Version:** [https://harunemreilhan.github.io/cg-unity-ilhan-ozatli/](https://harunemreilhan.github.io/cg-unity-ilhan-ozatli/)
- **GitHub Release (`v1.0` — Desktop Build):** [https://github.com/harunemreilhan/cg-unity-ilhan-ozatli/releases/tag/v1.0](https://github.com/harunemreilhan/cg-unity-ilhan-ozatli/releases/tag/v1.0)
- **Presentation Slides (`/docs`):** [docs/Presentation_Slides_Ilhan_Ozatli.pdf](docs/Presentation_Slides_Ilhan_Ozatli.pdf)
- **Demo Video (2–3 min):** [Watch the demo video](https://harunemreilhan.github.io/cg-unity-ilhan-ozatli/media/demo_video.mp4)

---

## Description
An interactive 3D Car Showroom built with **Unity 6 (`6000.6.6f1`, URP)** and deployed live to **WebGL** via GitHub Pages. Visitors explore a modern automotive gallery featuring a sports car rotating on a custom-modeled PBR podium with an emissive info kiosk, a tiled showroom floor, a panoramic HDRI sunset skybox, animated UV and procedurally textured displays, transparent glass panels, and an automated keyframe-animated glass door. Users can switch between Perspective and Orthographic projection, take a cinematic De Casteljau Bézier camera tour, click objects via `Physics.Raycast` to toggle between a custom HLSL Blinn-Phong car paint shader and a Hologram scanline shader, launch a physics ball that triggers the automatic door, watch a rigged showroom guide patrol with an Animator Blend Tree (`Idle → Walk → Run`), and inspect real-time FPS/Shadows/Post-Processing in the debug panel.

---

## Screenshots

![Car paint and hologram shaders](docs/media/demo.gif)

| Showroom hall | Car paint (Blinn-Phong) |
| :---: | :---: |
| ![Showroom hall](docs/media/screenshot_1_hall.png) | ![Car paint](docs/media/screenshot_2_ferrari_kiosk.png) |
| **Guide character (blend tree)** | **Hologram shader** |
| ![Guide character](docs/media/screenshot_3_guide.png) | ![Hologram](docs/media/screenshot_4_hologram.png) |

---

## Controls
- **`W / A / S / D` + `Arrow Keys` (or `Right-Click Drag`)** — Walk from the exterior plaza through the automatic sliding glass door and look freely around the showroom gallery
- **`Left Click`** — `Physics.Raycast` interact (Car / Shader Sphere toggles Blinn-Phong ↔ Hologram; Kiosk cycles paint colors; Physics Ball applies impulse)
- **`P`** — Toggle **Perspective ↔ Orthographic** projection at runtime
- **`C`** — Toggle **De Casteljau Bézier** cinematic camera rail tour
- **`H`** — Toggle **CarPaintBlinnPhong ↔ HologramScanline** custom shaders
- **`V`** — Cycle car paint colors (Rosso Red, Sapphire Blue, Modena Gold, Racing Green, Pearl Silver)
- **`Space`** — Launch dynamic `PhysicsBall` (demonstrates gravity, `OnCollisionEnter`, and `OnTriggerEnter` glass door)
- **`F1`** — Toggle `[B]` Bonus **Graphics Debug Panel** (Live FPS + Shadows ON/OFF + Post-Processing ON/OFF)
- **`Esc`** — Pause Menu (Resume, Restart Scene, Quit Application)

---

## Topic Mapping

| Topic | Requirement | Location (Scene / GameObject / Script / Shader) | Short Explanation |
| :--- | :--- | :--- | :--- |
| **3.1 Transformations** | `[M]` Transform hierarchy | `Assets/Showroom.unity` (`Turntable → CarRoot → WheelHub_wheel_fl → wheel_fl`) | 4-level hierarchy. The front wheels only steer in local space; the turntable carries them around in world space. The hubs are created in `TurntableController.cs` at the wheel centers |
| **3.1 Transformations** | `[M]` Scripted move/rotate/scale | `Assets/Scripts/TurntableController.cs` (`FloatingBadge`, `Turntable`) | Frame-rate independent move, rotate, and scale every frame using `Time.deltaTime` |
| **3.1 Transformations** | `[M]` Quaternion rotations | `Assets/Scripts/TurntableController.cs`, `ShowroomCameraController.cs` | `Quaternion.AngleAxis`, `Quaternion.LookRotation`, and `Quaternion.Slerp` avoiding gimbal lock |
| **3.1 Transformations** | `[M]` Perspective ↔ Orthographic switch | `Assets/Scripts/ShowroomCameraController.cs` (`Main Camera`) | Runtime toggle via `P` key (and HUD button) between perspective and orthographic blueprint view |
| **3.1 Transformations** | `[M]` MVP chain explanation | `README.md` (Graphics Notes below) | Model → View → Projection matrix pipeline explained for the scene |
| **3.2 Modeling** | `[M]` Custom Blender model (`.blend` + FBX) | `Sources/Blender/PodiumKiosk.blend` (`Assets/RoleB/Models/PodiumKiosk.fbx`) | Custom UV-unwrapped showroom podium and kiosk created in Blender |
| **3.2 Modeling** | `[M]` Procedural mesh (`Mesh` API) | `Assets/Scripts/ProceduralTubeMesh.cs` (`CeilingLEDTube`) | Code-generated curved tube (`vertices`, `normals`, `uv`, `triangles`) swept along a Bézier curve |
| **3.2 Modeling** | `[M]` Bézier / spline curve | `Assets/Scripts/BezierCurve.cs` (`CameraRail`, `CeilingLEDTube`) | Custom De Casteljau Bézier evaluation used for both camera rail and procedural tube |
| **3.3 Texture Mapping** | `[M]` Clean UV unwrap | `Sources/Blender/PodiumKiosk.blend`, `Assets/RoleB/Textures/UV_Test.png` | Non-overlapping, unstretched UVs verified with UV test grid |
| **3.3 Texture Mapping** | `[M]` Multi-map PBR material | `Assets/RoleB/Materials/M_Podium_PBR.mat`, `M_Floor_PBR.mat` (`Metal032`, `Tiles074`) | Albedo, NormalGL, and packed Metallic/Smoothness maps (`R = metallic`, `A = 1 - roughness`) |
| **3.3 Texture Mapping** | `[M]` Tiling + Animated UV | `Assets/RoleB/Prefabs/ShowroomFloor.prefab`, `AnimatedUV_Display.prefab` (`UVScroller.cs`) | Deliberately tiled showroom floor + runtime scrolling UV offset on digital display |
| **3.3 Texture Mapping** | `[M]` Procedural texture | `Assets/RoleB/Scripts/ProceduralStripes.cs` (`AnimatedUV_Display.prefab`) | 256×256 diagonal stripe `Texture2D` generated procedurally in C# |
| **3.3 Texture Mapping** | `[M]` Skybox + filtering/mipmap note | `Assets/RoleB/Materials/M_Showroom_Sky.mat` (`industrial_sunset_02_1k.hdr`) | 360° Panoramic HDRI skybox with Trilinear filtering & mipmaps (see Graphics Notes) |
| **3.4 Shading** | `[M]` Two custom shaders | `Assets/Shaders/CarPaintBlinnPhong.shader` & `Assets/Shaders/HologramScanline.shader` | Two hand-written URP HLSL shaders (Blinn-Phong + Fresnel car paint; transparent Fresnel + scanline hologram) |
| **3.4 Shading** | `[M]` Custom lighting model | `Assets/Shaders/CarPaintBlinnPhong.shader` (`CarPaintMat.mat`) | Per-pixel Ambient + Lambert diffuse (`N·L`) + Blinn-Phong specular (`N·H`) + Fresnel rim (`1 - N·V`) |
| **3.4 Shading** | `[M]` Normal mapping | `Assets/RoleB/Materials/M_Floor_PBR.mat`, `M_Podium_PBR.mat` | Tangent-space OpenGL normal maps on podium and showroom floor |
| **3.4 Shading** | `[M]` Transparent / emissive material | `Assets/RoleB/Materials/M_Glass.mat`, `M_Kiosk_Screen.mat`, `Assets/Materials/HologramMat.mat` | Transparent glass panel, transparent hologram shader, and emissive kiosk screen |
| **3.5 Rendering** | `[M]` 3 light types + real-time shadows | `Assets/RoleB/Prefabs/ShowroomLighting.prefab`, `Directional Light` | Directional, Point, and Spot lights with tuned shadow bias to avoid acne & Peter Panning |
| **3.5 Rendering** | `[M]` Baked/mixed lighting + Reflection Probe | `Assets/Showroom/` (lightmaps, `LightingData.asset`), `StudioFill_Left/Right`, `ShowroomLighting.prefab` (`ShowroomLightProbes`, `ShowroomReflection`) | The two studio lights are Mixed: direct light is real-time, bounced light is baked into 3 lightmaps and the light probes. A Reflection Probe captures the showroom |
| **3.5 Rendering** | `[M]` Linear color space + Post-processing | `Global Volume` (`ShowroomPostProcessProfile.asset`), `Main Camera` (FXAA) | Linear color space, FXAA anti-aliasing, ACES Tonemapping, Bloom, Vignette |
| **3.5 Rendering** | `[M]` Raycasting interaction | `Assets/Scripts/ShowroomRaycaster.cs` (`ShowroomManagers`) | `Physics.Raycast` from camera on left click to toggle shaders, cycle colors, or launch physics ball |
| **3.5 Rendering** | `[M]` Culling & WebGL ≥ 30 FPS | `Assets/Showroom.unity`, `docs/` WebGL build | Frustum/Occlusion culling, SRP Batcher CBUFFERs, lightweight geometry (≥ 30 FPS in WebGL) |
| **3.5 Rendering** | `[B]` In-app debug menu | `Assets/Scripts/ShowroomUIManager.cs` (`[F1]` panel) | Live FPS counter + runtime Shadows ON/OFF and Post-Processing ON/OFF toggles |
| **3.6 Animation & Sim** | `[M]` Keyframe animation (non-linear easing) | `Assets/RoleB/Animations/SlidingDoor_Open.anim`, `AnimatedGlassDoor_Rig.prefab` | Non-linear ease-in/ease-out sliding glass door animation in Unity Animation window |
| **3.6 Animation & Sim** | `[M]` Rigged character + Animator blend tree | `Assets/Models/XbotGuide.fbx` (`ShowroomGuide`), `Assets/Animations/ShowroomGuide.controller`, `ShowroomGuidePatrol.cs` | Credited Mixamo character (Humanoid rig, `SkinnedMeshRenderer`) with a 1D Blend Tree. `Speed` is the real speed in m/s: `Idle (0) → Walk (1.65) → Run (3.6)` |
| **3.6 Animation & Sim** | `[M]` Physics simulation + events | `Assets/RoleB/Prefabs/PhysicsBall.prefab`, `ShowroomPhysicsDemo.cs`, `GlassDoorTrigger.cs` | Dynamic `Rigidbody` + gravity + impulse (`Space`), `OnCollisionEnter`, and `OnTriggerEnter` door trigger |
| **3.6 Animation & Sim** | `[M]` Particle system | `Assets/RoleB/Prefabs/StageDustParticles.prefab` | Ambient showroom spotlight dust particle system |
| **3.7 Interaction** | `[M]` Input System | `ShowroomCameraController.cs`, `ShowroomRaycaster.cs`, `ShowroomUIManager.cs`, `ShowroomPhysicsDemo.cs` | Unity Input System (`Keyboard.current`, `Mouse.current`) |
| **3.7 Interaction** | `[M]` Start/Menu screen | `Assets/Scripts/ShowroomUIManager.cs` (`ShowroomManagers`) | Start Screen with Controls guide, `Esc` Pause Menu, Resume, Restart, and Quit |
| **3.7 Interaction** | `[M]` Audio | `Assets/Audio/ShowroomAmbient.wav`, `ClickSFX.wav` (`ShowroomAudio`) | Looping ambient showroom music + raycast/UI click SFX |

---

## Graphics Notes (Required Explanations)

- **Model → View → Projection (MVP) Chain (`3.1`):** Each vertex starts in **Object (Local) Space**. The **Model** matrix transforms it through the hierarchy (`Turntable → CarRoot → WheelHub_wheel_fl → wheel_fl`) into **World Space**. The **View** matrix (inverse of `Main Camera`'s transform) moves world coordinates into **Camera Space**. Finally, the **Projection** matrix (Perspective frustum or Orthographic box, toggled via `P`) maps coordinates into **Clip Space** for rasterization. In our HLSL shaders, `TransformObjectToWorld` (Model) and `TransformWorldToHClip` (View + Projection) execute this chain on the GPU.
- **Why Quaternions Avoid Gimbal Lock (`3.1`):** Sequential Euler rotations lose one degree of freedom when the middle axis reaches ±90° (*gimbal lock*) and interpolate unevenly. `Quaternion.AngleAxis`, `Quaternion.LookRotation`, and `Quaternion.Slerp` interpolate along the shortest arc on the 4D unit hypersphere with constant angular velocity and zero gimbal lock.
- **Texture Filtering & Mipmaps (`3.3`):** The panoramic HDRI skybox (`industrial_sunset_02_1k.hdr`) and PBR maps use **Trilinear filtering** with **mipmaps enabled**. Mipmaps prevent aliasing/shimmering at distance and grazing angles, while Trilinear filtering blends smoothly between adjacent mip levels.

---

## How to Run
- **Unity Version:** Unity 6 (`6000.6.6f1`)
- **Render Pipeline:** Universal Render Pipeline (URP) · Linear Color Space
- **Main Scene:** `Assets/Showroom.unity`
- **Build Targets:** WebGL (`docs/` → GitHub Pages, Gzip + Decompression Fallback) & macOS Desktop (`v1.0` Release)

---

## Team Contribution
- **Harun Emre Ilhan (`1008182`) — Role A:** Transform hierarchy & scripted transforms (`TurntableController.cs`), Quaternion camera & Perspective/Orthographic toggle (`ShowroomCameraController.cs`), De Casteljau Bézier curve (`BezierCurve.cs`), procedural Mesh API tube (`ProceduralTubeMesh.cs`), custom URP HLSL shaders (`CarPaintBlinnPhong.shader`, `HologramScanline.shader`), Raycasting (`ShowroomRaycaster.cs`), Start/Pause Menu & `[B]` Debug Panel (`ShowroomUIManager.cs`), Animator Blend Tree and patrol script for the Mixamo guide character (`ShowroomGuide.controller`, `ShowroomGuidePatrol.cs`), ambient/click audio, scene integration, WebGL & Release `v1.0` builds, presentation slides & documentation.
- **Muhammet Cagri Ozatli (`1006792`) — Role B:** Custom UV-unwrapped Blender model (`PodiumKiosk.blend`/`.fbx`), multi-map PBR materials (`Metal032`, `Tiles074`), tiled showroom floor, animated UV scrolling display (`UVScroller.cs`), procedural stripe texture (`ProceduralStripes.cs`), panoramic HDRI skybox (`M_Showroom_Sky.mat`), transparent glass & emissive kiosk materials, secondary sports car prefab (`SportsCar.prefab`), 3-light showroom rig + baked lightmaps + Reflection Probes (`ShowroomLighting.prefab`), Post-Processing profile (`ShowroomPostProcessProfile.asset`), non-linear keyframe sliding glass door (`SlidingDoor_Open.anim`, `AnimatedGlassDoor_Rig.prefab`), physics ball & trigger/collision scripts (`PhysicsBall.prefab`, `ShowroomPhysicsDemo.cs`, `GlassDoorTrigger.cs`), and particle system (`StageDustParticles.prefab`).

---

## Credits & Licenses
- **PBR Metal Texture (`Metal032`):** ambientCG — CC0 1.0 ([Asset](https://ambientcg.com/view?id=Metal032) · [License](https://docs.ambientcg.com/license/))
- **PBR Tile Texture (`Tiles074`):** ambientCG — CC0 1.0 ([Asset](https://ambientcg.com/view?id=Tiles074) · [License](https://docs.ambientcg.com/license/))
- **Panoramic HDRI Skybox (`Industrial Sunset 02`):** Sergej Majboroda via Poly Haven — CC0 1.0 ([Asset](https://polyhaven.com/a/industrial_sunset_02) · [License](https://polyhaven.com/license))
- **Secondary Sports Car Model (`Ferrari 458 Italia` — `ferrari.glb` converted to FBX):** Three.js Examples — MIT License ([Source](https://github.com/mrdoob/three.js/tree/dev/examples/models/gltf))
- **Rigged Humanoid Guide (`Xbot` — `Xbot.glb` converted to FBX):** Mixamo via Three.js Examples — MIT License ([Source](https://github.com/mrdoob/three.js/tree/dev/examples/models/gltf))
- **Secondary Low-Poly Car Model (`Kenney Car Kit – sedan-sports.fbx`):** Kenney — CC0 1.0 ([Asset](https://kenney.nl/assets/car-kit) · Local copy: `Assets/RoleB/Models/KenneyCar/License.txt`)
- **Showroom Ambient & Click Audio (`ShowroomAmbient.wav`, `ClickSFX.wav`):** Procedurally synthesized in Python by the team (CC0).

---

## AI-Tool Disclosure
AI assistance (Antigravity / ChatGPT / Claude) was used for project planning, troubleshooting Unity/URP/Git LFS configuration, scaffolding and simplifying scripts/shaders/editor automation, debugging the character animation, and structuring documentation and slides. All code, shaders, models, and graphics theory in the project have been reviewed and can be explained by the team members during the presentation and Q&A.
