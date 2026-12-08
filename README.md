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
*(To be finalized with Unity Input System bindings)*
- `W / A / S / D` — Move around the showroom
- `Mouse Move` — Look / Orbit camera
- `Left Click` — Raycast interact (doors, headlights, paint/shader selector)
- `C` — Switch camera mode (Free Walk / Bézier Rail / Orthographic Blueprint)
- `Esc` — Pause / Controls menu

---

## Topic Mapping

| Topic | Requirement | Location (Scene / GameObject / Script / Shader) | Short Explanation |
| :--- | :--- | :--- | :--- |
| **3.1 Transformations** | `[M]` Transform hierarchy | *TBD* | `Turntable → CarRoot → WheelHub → Wheel` showing local vs world space |
| **3.1 Transformations** | `[M]` Scripted move/rotate/scale | *TBD* | Frame-rate independent `Time.deltaTime` transforms |
| **3.1 Transformations** | `[M]` Quaternion rotations | *TBD* | `Quaternion.Slerp` / `Quaternion.LookRotation` avoiding gimbal lock |
| **3.1 Transformations** | `[M]` Perspective ↔ Orthographic switch | *TBD* | Runtime camera projection toggle + FOV control |
| **3.1 Transformations** | `[M]` MVP chain explanation | *README (TBD)* | Model → View → Projection explanation for the scene |
| **3.2 Modeling** | `[M]` Custom Blender model (`.blend` + FBX) | *TBD* | Custom modeled & UV-unwrapped vehicle/showroom centerpiece |
| **3.2 Modeling** | `[M]` Procedural mesh (`Mesh` API) | *TBD* | Code-generated curved LED strip / barrier tube mesh |
| **3.2 Modeling** | `[M]` Bézier / spline curve | *TBD* | Custom De Casteljau Bézier path for camera rail & procedural mesh |
| **3.3 Texture Mapping** | `[M]` Clean UV unwrap | *TBD* | Non-overlapping, unstretched UVs on Blender model |
| **3.3 Texture Mapping** | `[M]` Multi-map PBR material | *TBD* | Albedo, Normal, Metallic/Smoothness, AO maps |
| **3.3 Texture Mapping** | `[M]` Tiling + Animated UV | *TBD* | Tiled showroom floor + scrolling UV digital display |
| **3.3 Texture Mapping** | `[M]` Procedural texture | *TBD* | Code/Shader Graph generated texture |
| **3.3 Texture Mapping** | `[M]` Skybox + filtering/mipmap note | *TBD* | Studio/city panoramic skybox + filtering/mipmap choices |
| **3.4 Shading** | `[M]` Two custom shaders | *TBD* | Custom Car Paint HLSL shader + Hologram/Dissolve shader |
| **3.4 Shading** | `[M]` Custom lighting model | *TBD* | Lambert diffuse + Blinn-Phong specular (+ Fresnel rim) |
| **3.4 Shading** | `[M]` Normal mapping | *TBD* | Normal-mapped showroom/vehicle surfaces |
| **3.4 Shading** | `[M]` Transparent / emissive material | *TBD* | Glass windows and emissive headlights / LEDs |
| **3.5 Rendering** | `[M]` 3 light types + real-time shadows | *TBD* | Directional, Point, Spot lights with tuned shadow bias |
| **3.5 Rendering** | `[M]` Baked/mixed lighting + Reflection Probe | *TBD* | Lightmaps / Light Probes + Reflection Probe on showroom car |
| **3.5 Rendering** | `[M]` Linear color space + Post-processing | *TBD* | AA, Tonemapping, Bloom, Vignette |
| **3.5 Rendering** | `[M]` Raycasting interaction | *TBD* | `Physics.Raycast` object selection & interaction |
| **3.5 Rendering** | `[M]` Culling & WebGL ≥ 30 FPS | *TBD* | Frustum/Occlusion culling enabled |
| **3.6 Animation & Sim** | `[M]` Keyframe animation (non-linear easing) | *TBD* | Showroom door / platform animation |
| **3.6 Animation & Sim** | `[M]` Rigged character + Animator blend tree | *TBD* | Showroom guide (`Idle → Walk → Run`) |
| **3.6 Animation & Sim** | `[M]` Physics simulation + events | *TBD* | Rigidbodies, colliders, `OnTriggerEnter` / `OnCollisionEnter` |
| **3.6 Animation & Sim** | `[M]` Particle system | *TBD* | Stage fog / exhaust / dust particles |
| **3.7 Interaction** | `[M]` Input System | *TBD* | Unity Input System (keyboard & mouse) |
| **3.7 Interaction** | `[M]` Start/Menu screen | *TBD* | Controls panel, Restart, Quit |
| **3.7 Interaction** | `[M]` Audio | *TBD* | Background showroom music & SFX |

---

## How to Run
- **Unity Version:** Unity 6 (`6000.6.6f1`)
- **Render Pipeline:** Universal Render Pipeline (URP)
- **Main Scene:** `Assets/Scenes/SampleScene.unity` *(will be renamed/expanded to `Showroom.unity`)*
- **Build Target:** WebGL (GitHub Pages via `/docs`) & Desktop Release (`v1.0`)

---

## Team Contribution
- **Harun Emre Ilhan (`1008182`):** *TBD*
- **Muhammet Cagri Ozatli (`1006792`):** *TBD*

---

## Credits & Licenses
*(All external assets, textures, Mixamo rigs, and audio tracks will be listed here with links and licenses.)*

---

## AI-Tool Disclosure
AI assistance (Antigravity) was used to help organize the project plan, initial repository configuration, and documentation templates. All Unity scenes, shaders, models, and C# code will be understood and explained by the team members.
