# Interactive 3D Car Showroom

**Course:** Computer Graphics · Winter Semester 2026/27 (International Balkan University)  
**Lecturer:** Asst. Amra Abazi  
**Project Type:** Interactive Application / Scene  

### Team Members
- **Harun Emre Ilhan** — `1008182`
- **Muhammet Cagri Ozatli** — `1006792`

---

## Links
- **Live WebGL Version:** *(Coming soon — GitHub Pages: `https://harunemreilhan.github.io/cg-unity-ilhan-ozatli/`)*
- **Demo Video (2–3 min):** *(Coming soon)*
- **GitHub Release (`v1.0`):** *(Coming soon)*

---

## Description
An interactive 3D Car Showroom built with **Unity 6 LTS (URP)** and deployed to **WebGL**. Visitors can freely explore a modern automotive gallery featuring a centerpiece sports car on a rotating display turntable, switch to a cinematic Bézier-curve camera rail or an orthographic technical blueprint view, and interact with vehicle parts via raycasting (opening doors, toggling headlights, switching custom shaders and paint finishes). The scene demonstrates the full computer-graphics pipeline—transformations, procedural & Blender modeling, UV/PBR texture mapping, custom HLSL/Shader Graph shading, lighting & post-processing, and animation & physics simulation.

---

## Screenshots
*(To be added during development — at least 3 screenshots and 1 GIF of the running application.)*

---

## Controls
- `P` — Toggle **Perspective ↔ Orthographic** camera projection at runtime
- `C` — Toggle **Bézier Curve** cinematic camera rail tour
- *(Additional controls for raycast interaction, free walk, and menu UI will be added in M3.)*

---

## Topic Mapping

| Topic | Requirement | Location (Scene / GameObject / Script / Shader) | Short Explanation |
| :--- | :--- | :--- | :--- |
| **3.1 Transformations** | `[M]` Transform hierarchy | `Assets/Showroom.unity` (`Turntable → CarRoot → WheelHub_FL → Wheel_FL`) | 4-level hierarchy showing local vs. world space composition |
| **3.1 Transformations** | `[M]` Scripted move/rotate/scale | `Assets/Scripts/TurntableController.cs` (`FloatingBadge`, `Turntable`) | Frame-rate independent move, rotate, and scale using `Time.deltaTime` |
| **3.1 Transformations** | `[M]` Quaternion rotations | `Assets/Scripts/TurntableController.cs`, `ShowroomCameraController.cs` | `Quaternion.AngleAxis`, `Quaternion.LookRotation`, and `Quaternion.Slerp` avoiding gimbal lock |
| **3.1 Transformations** | `[M]` Perspective ↔ Orthographic switch | `Assets/Scripts/ShowroomCameraController.cs` (`Main Camera`) | Runtime toggle via `P` key between perspective view and orthographic blueprint view |
| **3.1 Transformations** | `[M]` MVP chain explanation | `README.md` (see Graphics Notes below) | Model → View → Projection transformation chain in the showroom |
| **3.2 Modeling** | `[M]` Custom Blender model (`.blend` + FBX) | `Sources/Blender/PodiumKiosk.blend`, `Assets/RoleB/Models/PodiumKiosk.fbx`, `Assets/RoleB/Prefabs/PodiumKiosk.prefab` | Custom UV-unwrapped showroom podium & info kiosk created in Blender |
| **3.2 Modeling** | `[M]` Procedural mesh (`Mesh` API) | `Assets/Scripts/ProceduralTubeMesh.cs` (`CeilingLEDTube`) | Code-generated curved tube (`vertices`, `normals`, `uv`, `triangles`) swept along a Bézier curve |
| **3.2 Modeling** | `[M]` Bézier / spline curve | `Assets/Scripts/BezierCurve.cs` (`CameraRail`, `CeilingLEDTube`) | Custom De Casteljau Bézier evaluation used for both camera rail and procedural tube |
| **3.3 Texture Mapping** | `[M]` Clean UV unwrap | `Sources/Blender/PodiumKiosk.blend`, `Assets/RoleB/Textures/UV_Test.png` | Non-overlapping, unstretched UVs verified with UV test grid |
| **3.3 Texture Mapping** | `[M]` Multi-map PBR material | `Assets/RoleB/Materials/M_Podium_PBR.mat`, `M_Floor_PBR.mat` (`Metal032`, `Tiles074`) | Albedo, NormalGL, and packed Metallic/Smoothness maps (`R = metallic`, `A = 1 - roughness`) |
| **3.3 Texture Mapping** | `[M]` Tiling + Animated UV | `Assets/RoleB/Prefabs/ShowroomFloor.prefab`, `AnimatedUV_Display.prefab` (`UVScroller.cs`) | Deliberately tiled showroom floor + runtime scrolling UV offset on digital display |
| **3.3 Texture Mapping** | `[M]` Procedural texture | `Assets/RoleB/Scripts/ProceduralStripes.cs` (`AnimatedUV_Display.prefab`) | 256×256 diagonal stripe `Texture2D` generated procedurally in C# |
| **3.3 Texture Mapping** | `[M]` Skybox + filtering/mipmap note | `Assets/RoleB/Materials/M_Showroom_Sky.mat` (`industrial_sunset_02_1k.hdr`) | 360° Panoramic HDRI skybox with Trilinear filtering & mipmaps (see Graphics Notes below) |
| **3.4 Shading** | `[M]` Two custom shaders | `Assets/Shaders/CarPaintBlinnPhong.shader` *(Shader 2: Hologram/Dissolve planned for M3)* | Custom URP HLSL car paint shader with ambient, diffuse, specular, and Fresnel rim |
| **3.4 Shading** | `[M]` Custom lighting model | `Assets/Shaders/CarPaintBlinnPhong.shader` (`CarPaintMat.mat`) | Hand-written Lambert diffuse (`N·L`) + Blinn-Phong specular (`N·H`) + Fresnel (`1 - N·V`) |
| **3.4 Shading** | `[M]` Normal mapping | `Assets/RoleB/Materials/M_Floor_PBR.mat`, `M_Podium_PBR.mat` | Tangent-space OpenGL normal maps on podium and showroom floor |
| **3.4 Shading** | `[M]` Transparent / emissive material | `Assets/RoleB/Materials/M_Glass.mat` (`GlassPanel.prefab`), `M_Kiosk_Screen.mat` | Transparent showroom glass panel and emissive kiosk screen |
| **3.5 Rendering** | `[M]` 3 light types + real-time shadows | *Planned for M3* | Directional, Point, Spot lights with tuned shadow bias |
| **3.5 Rendering** | `[M]` Baked/mixed lighting + Reflection Probe | *Planned for M3* | Lightmaps / Light Probes + Reflection Probe on showroom car |
| **3.5 Rendering** | `[M]` Linear color space + Post-processing | Linear Color Space enabled; *Post-Processing Volume tuning in M3* | AA, Tonemapping, Bloom, Vignette |
| **3.5 Rendering** | `[M]` Raycasting interaction | *Planned for M3* | `Physics.Raycast` object selection & interaction |
| **3.5 Rendering** | `[M]` Culling & WebGL ≥ 30 FPS | *Planned for M3* | Frustum/Occlusion culling enabled |
| **3.6 Animation & Sim** | `[M]` Keyframe animation (non-linear easing) | *Planned for M3* | Showroom door / platform animation |
| **3.6 Animation & Sim** | `[M]` Rigged character + Animator blend tree | *Planned for M3* | Showroom guide (`Idle → Walk → Run`) |
| **3.6 Animation & Sim** | `[M]` Physics simulation + events | *Planned for M3* | Rigidbodies, colliders, `OnTriggerEnter` / `OnCollisionEnter` |
| **3.6 Animation & Sim** | `[M]` Particle system | *Planned for M3* | Stage fog / exhaust / dust particles |
| **3.7 Interaction** | `[M]` Input System | `Assets/Scripts/ShowroomCameraController.cs` *(expanded in M3)* | Unity Input System (`Keyboard.current`) |
| **3.7 Interaction** | `[M]` Start/Menu screen | *Planned for M3* | Controls panel, Restart, Quit |
| **3.7 Interaction** | `[M]` Audio | *Planned for M3* | Background showroom music & SFX |

---

## Graphics Notes (Required Explanations)

- **Model → View → Projection (MVP) Chain (`3.1`):** Each mesh vertex begins in **Object (Local) Space**. The **Model** matrix transforms it through the parent hierarchy (`Turntable → CarRoot → WheelHub → Wheel`) into **World Space**. The **View** matrix (inverse of `Main Camera`'s transform) moves world coordinates into **Camera Space**. Finally, the **Projection** matrix (either Perspective frustum or Orthographic parallel box, toggled at runtime via `P`) maps coordinates into **Clip Space** for rasterization. In `CarPaintBlinnPhong.shader`, `GetVertexPositionInputs(IN.positionOS.xyz)` performs this MVP chain on the GPU.
- **Why Quaternions Avoid Gimbal Lock (`3.1`):** Sequential Euler angle rotations lose one degree of freedom when the middle axis reaches ±90° (*gimbal lock*), causing erratic interpolation. Using `Quaternion.AngleAxis`, `Quaternion.LookRotation`, and `Quaternion.Slerp` represents orientations on the 4D unit hypersphere, ensuring shortest-path, constant-angular-velocity rotations without gimbal lock.
- **Texture Filtering & Mipmaps (`3.3`):** The panoramic HDRI skybox (`industrial_sunset_02_1k.hdr`) and PBR maps use **Trilinear filtering** with **mipmaps enabled**. Mipmaps pre-filter downscaled texture levels to prevent shimmering/aliasing at grazing angles and distances, while Trilinear filtering blends smoothly between adjacent mip levels to eliminate visible transition seams.

---

## How to Run
- **Unity Version:** Unity 6 (`6000.6.6f1`)
- **Render Pipeline:** Universal Render Pipeline (URP)
- **Main Scene:** `Assets/Showroom.unity` (Role B test scene: `Assets/RoleB/Scenes/RoleB_AssetTest.unity`)
- **Build Target:** WebGL (GitHub Pages via `/docs`) & Desktop Release (`v1.0`)

---

## Team Contribution
- **Harun Emre Ilhan (`1008182`) — Role A:** Transform hierarchy & scripted transforms (`TurntableController.cs`), Quaternion camera & Perspective/Orthographic toggle (`ShowroomCameraController.cs`), De Casteljau Bézier curve (`BezierCurve.cs`), procedural Mesh API tube (`ProceduralTubeMesh.cs`), custom URP HLSL Blinn-Phong + Fresnel car paint shader (`CarPaintBlinnPhong.shader`).
- **Muhammet Cagri Ozatli (`1006792`) — Role B:** Custom UV-unwrapped Blender model (`PodiumKiosk.blend` / `.fbx`), multi-map PBR materials (`Metal032`, `Tiles074`), tiled showroom floor, animated UV scrolling display (`UVScroller.cs`), procedural stripe texture (`ProceduralStripes.cs`), panoramic HDRI skybox (`M_Showroom_Sky.mat`), transparent glass & emissive kiosk materials, and secondary sports car prefab (`SportsCar.prefab`).

---

## Credits & Licenses
- **PBR Metal Texture (`Metal032`):** ambientCG — CC0 1.0 ([Asset](https://ambientcg.com/view?id=Metal032) · [License](https://docs.ambientcg.com/license/))
- **PBR Tile Texture (`Tiles074`):** ambientCG — CC0 1.0 ([Asset](https://ambientcg.com/view?id=Tiles074) · [License](https://docs.ambientcg.com/license/))
- **Panoramic HDRI Skybox (`Industrial Sunset 02`):** Sergej Majboroda via Poly Haven — CC0 1.0 ([Asset](https://polyhaven.com/a/industrial_sunset_02) · [License](https://polyhaven.com/license))
- **Secondary Sports Car Model (`Kenney Car Kit – sedan-sports.fbx`):** Kenney — CC0 1.0 ([Asset](https://kenney.nl/assets/car-kit) · Local copy: `Assets/RoleB/Models/KenneyCar/License.txt`)

---

## AI-Tool Disclosure
AI assistance (Antigravity) was used to help organize the project plan, initial repository configuration, and documentation templates. All Unity scenes, shaders, models, and C# code will be understood and explained by the team members.
