# GuideQuestions ShapeController 实现计划 · Part 2（Task 6～13）

本文档为 [`2026-05-03-guidequestions-shapecontrollers.md`](2026-05-03-guidequestions-shapecontrollers.md) 的续篇，包含 **A1～A4、D1～D4** 的完整可粘贴 C# 与绑定说明。

**约定：** `t = GuideQuestionsShapeInterpolation.NormalizedT(value)`；不在运行时修改 VFX 的 Gradient / AnimationCurve / Texture 引用（`A4` 的 `Color` gradient、`D2` 的 `圆圈向内或向外` curve 保持预制体默认）。

---

### Task 6: A1ShapeController

**Files:**
- Modify: `Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/A1ShapeController.cs`
- Prefab: `Assets/Prefabs/QuestionShapes/A1.prefab` — 根物体 `MeshRenderer`；子物体 `A1 (1)` 上 `VisualEffect`

- [ ] **Step 1: 完整替换 `A1ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class A1ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheMeshDefaults();

        #endregion

        #region A1ShapeController

        private static readonly int P2 = Shader.PropertyToID("__2");
        private static readonly int P3 = Shader.PropertyToID("__3");
        private static readonly int P4 = Shader.PropertyToID("__4");
        private static readonly int P5 = Shader.PropertyToID("__5");
        private static readonly int P6 = Shader.PropertyToID("__6");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        private static readonly int VfxSwirlsSize = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxParticlesRate = Shader.PropertyToID("ParticlesRate");

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _b2 = 0.02f;
        private float _b3 = 109.44f;
        private float _b4 = 2.89f;
        private float _b5 = 0.13f;
        private float _b6 = 0f;
        private float _smooth = 0.5f;

        private void CacheMeshDefaults()
        {
            if (_cached || meshRenderer == null)
                return;
            var mat = meshRenderer.sharedMaterial;
            if (mat == null)
                return;
            if (mat.HasProperty(P2)) _b2 = mat.GetFloat(P2);
            if (mat.HasProperty(P3)) _b3 = mat.GetFloat(P3);
            if (mat.HasProperty(P4)) _b4 = mat.GetFloat(P4);
            if (mat.HasProperty(P5)) _b5 = mat.GetFloat(P5);
            if (mat.HasProperty(P6)) _b6 = mat.GetFloat(P6);
            if (mat.HasProperty(SmoothnessId)) _smooth = mat.GetFloat(SmoothnessId);
            _cached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (meshRenderer != null)
            {
                CacheMeshDefaults();
                _mpb ??= new MaterialPropertyBlock();
                meshRenderer.GetPropertyBlock(_mpb);
                _mpb.SetFloat(P2, Mathf.Lerp(_b2 * 2f, _b2 * 0.35f, t));
                _mpb.SetFloat(P3, Mathf.Lerp(_b3 * 0.62f, _b3 * 1.18f, t));
                _mpb.SetFloat(P4, Mathf.Lerp(_b4 * 2f, _b4 * 0.25f, t));
                _mpb.SetFloat(P5, Mathf.Lerp(_b5 * 0.35f, _b5 * 1.55f, t));
                _mpb.SetFloat(P6, Mathf.Lerp(_b6, _b6 + 0.025f, t));
                _mpb.SetFloat(SmoothnessId, Mathf.Lerp(0.14f, Mathf.Min(0.94f, _smooth + 0.32f), t));
                meshRenderer.SetPropertyBlock(_mpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxSwirlsSize, Mathf.Lerp(4.5f, 11.2f, t));
                visualEffect.SetFloat(VfxParticlesRate, Mathf.Lerp(40f, 88f, t));
            }
        }

        #endregion
    }
}
```

- [ ] **Step 2: Inspector** — `meshRenderer` → 根 `A1`；`visualEffect` → 子物体 `A1 (1)`。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/A1ShapeController.cs Assets/Prefabs/QuestionShapes/A1.prefab
git commit -m "feat(GuideQuestions): implement A1ShapeController mesh and VFX"
```

---

### Task 7: A2ShapeController

**Files:**
- Modify: `MotionShader/A2ShapeController.cs`
- Prefab: `A2.prefab` — 根 `MeshRenderer`；子 `A2` 上 `VisualEffect`（`SwirlsSize`, `BeamSize`）

- [ ] **Step 1: 完整替换 `A2ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class A2ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheMeshDefaults();

        #endregion

        #region A2ShapeController

        private static readonly int P2 = Shader.PropertyToID("__2");
        private static readonly int P3 = Shader.PropertyToID("__3");
        private static readonly int P4 = Shader.PropertyToID("__4");
        private static readonly int P5 = Shader.PropertyToID("__5");
        private static readonly int P6 = Shader.PropertyToID("__6");
        private static readonly int P8 = Shader.PropertyToID("__8");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        private static readonly int VfxSwirlsSize = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxBeamSize = Shader.PropertyToID("BeamSize");

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _b2 = 0.01f;
        private float _b3 = 116.1f;
        private float _b4 = 0.02f;
        private float _b5 = 0.6f;
        private float _b6 = 0f;
        private float _b8 = 1.83f;
        private float _smooth = 0.5f;

        private void CacheMeshDefaults()
        {
            if (_cached || meshRenderer == null)
                return;
            var mat = meshRenderer.sharedMaterial;
            if (mat == null)
                return;
            if (mat.HasProperty(P2)) _b2 = mat.GetFloat(P2);
            if (mat.HasProperty(P3)) _b3 = mat.GetFloat(P3);
            if (mat.HasProperty(P4)) _b4 = mat.GetFloat(P4);
            if (mat.HasProperty(P5)) _b5 = mat.GetFloat(P5);
            if (mat.HasProperty(P6)) _b6 = mat.GetFloat(P6);
            if (mat.HasProperty(P8)) _b8 = mat.GetFloat(P8);
            if (mat.HasProperty(SmoothnessId)) _smooth = mat.GetFloat(SmoothnessId);
            _cached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (meshRenderer != null)
            {
                CacheMeshDefaults();
                _mpb ??= new MaterialPropertyBlock();
                meshRenderer.GetPropertyBlock(_mpb);
                _mpb.SetFloat(P2, Mathf.Lerp(_b2 * 2.2f, _b2 * 0.3f, t));
                _mpb.SetFloat(P3, Mathf.Lerp(_b3 * 0.58f, _b3 * 1.2f, t));
                _mpb.SetFloat(P4, Mathf.Lerp(_b4 * 2.5f, _b4 * 0.2f, t));
                _mpb.SetFloat(P5, Mathf.Lerp(_b5 * 0.4f, _b5 * 1.5f, t));
                _mpb.SetFloat(P6, Mathf.Lerp(_b6, _b6 + 0.03f, t));
                _mpb.SetFloat(P8, Mathf.Lerp(_b8 * 0.55f, _b8 * 1.35f, t));
                _mpb.SetFloat(SmoothnessId, Mathf.Lerp(0.15f, Mathf.Min(0.95f, _smooth + 0.3f), t));
                meshRenderer.SetPropertyBlock(_mpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxSwirlsSize, Mathf.Lerp(4f, 12f, t));
                visualEffect.SetFloat(VfxBeamSize, Mathf.Lerp(4f, 14f, t));
            }
        }

        #endregion
    }
}
```

- [ ] **Step 2: Inspector** — `meshRenderer` → 根 `A2`；`visualEffect` → 子物体 `A2`（含 VFX 的子节点）。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/A2ShapeController.cs Assets/Prefabs/QuestionShapes/A2.prefab
git commit -m "feat(GuideQuestions): implement A2ShapeController mesh and VFX"
```

---

### Task 8: A3ShapeController（仅 VFX）

**Files:**
- Modify: `MotionShader/A3ShapeController.cs`

- [ ] **Step 1: 完整替换 `A3ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class A3ShapeController : BaseShapeController
    {
        #region A3ShapeController

        private static readonly int BeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int ParticlesRate = Shader.PropertyToID("ParticlesRate");
        private static readonly int ParticlesSize = Shader.PropertyToID("ParticlesSize");
        private static readonly int RaysSize = Shader.PropertyToID("RaysSize");
        private static readonly int SmokeSize = Shader.PropertyToID("SmokeSize");
        private static readonly int SwirlsSize = Shader.PropertyToID("SwirlsSize");
        private static readonly int ColorId = Shader.PropertyToID("Color");
        private static readonly int Color02Id = Shader.PropertyToID("Color02");

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(BeamSize, Mathf.Lerp(2.4f, 6.2f, t));
            visualEffect.SetFloat(ParticlesRate, Mathf.Lerp(0.65f, 2.4f, t));
            visualEffect.SetFloat(ParticlesSize, Mathf.Lerp(0.95f, 2.55f, t));
            visualEffect.SetFloat(RaysSize, Mathf.Lerp(2.2f, 6f, t));
            visualEffect.SetFloat(SmokeSize, Mathf.Lerp(2f, 9.5f, t));
            visualEffect.SetFloat(SwirlsSize, Mathf.Lerp(1.4f, 4.2f, t));

            var cLo = new Vector4(0.85f, 0.18f, 0.22f, 1f);
            var cHi = new Vector4(1.7f, 0.42f, 0.78f, 1f);
            var c2Lo = new Vector4(0.35f, 0f, 0.05f, 1f);
            var c2Hi = new Vector4(1.05f, 0.12f, 0.18f, 1f);
            visualEffect.SetVector4(ColorId, Vector4.Lerp(cLo, cHi, t));
            visualEffect.SetVector4(Color02Id, Vector4.Lerp(c2Lo, c2Hi, t));
        }

        #endregion
    }
}
```

- [ ] **Step 2: Inspector** — 根 `A3` 上 `VisualEffect` 赋给字段。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/A3ShapeController.cs Assets/Prefabs/QuestionShapes/A3.prefab
git commit -m "feat(GuideQuestions): implement A3ShapeController VFX"
```

---

### Task 9: A4ShapeController（根 Mesh + 子 VFX，跳过 Gradient）

**Files:**
- Modify: `MotionShader/A4ShapeController.cs`
- Prefab: 根 `A4` `MeshRenderer`；子 `P1 1` 上 `VisualEffect`

- [ ] **Step 1: 完整替换 `A4ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class A4ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheMeshDefaults();

        #endregion

        #region A4ShapeController

        private static readonly int P2 = Shader.PropertyToID("__2");
        private static readonly int P3 = Shader.PropertyToID("__3");
        private static readonly int P4 = Shader.PropertyToID("__4");
        private static readonly int P5 = Shader.PropertyToID("__5");
        private static readonly int P6 = Shader.PropertyToID("__6");
        private static readonly int P8 = Shader.PropertyToID("__8");
        private static readonly int P9 = Shader.PropertyToID("__9");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        private static readonly int VfxSphereRadiusLower = Shader.PropertyToID("sphereRadius");
        private static readonly int VfxMaxLifeTime = Shader.PropertyToID("MaxLifeTime");
        private static readonly int VfxAttractionSpeed = Shader.PropertyToID("AtrractionSpeed");
        private static readonly int VfxParticleSizeCn = Shader.PropertyToID("粒子大小");
        private static readonly int VfxStickForce = Shader.PropertyToID("StickForce");
        private static readonly int VfxStickDistance = Shader.PropertyToID("StickDistance");
        private static readonly int VfxAttractionForce = Shader.PropertyToID("AttractionForce");
        private static readonly int VfxMinSize = Shader.PropertyToID("MinSize");
        private static readonly int VfxWaveFrequency = Shader.PropertyToID("WaveFrequency");
        private static readonly int VfxBeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int VfxSpawnRate = Shader.PropertyToID("SpawnRate");
        private static readonly int VfxMaxSize = Shader.PropertyToID("MaxSize");
        private static readonly int VfxSphereRadiusUpper = Shader.PropertyToID("SphereRadius");
        private static readonly int VfxWaveIntensity = Shader.PropertyToID("WaveIntensity");

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _b2, _b3, _b4, _b5, _b6, _b8, _b9, _smooth;

        private void CacheMeshDefaults()
        {
            if (_cached || meshRenderer == null)
                return;
            var mat = meshRenderer.sharedMaterial;
            if (mat == null)
                return;
            _b2 = mat.HasProperty(P2) ? mat.GetFloat(P2) : 0.02f;
            _b3 = mat.HasProperty(P3) ? mat.GetFloat(P3) : 108.5f;
            _b4 = mat.HasProperty(P4) ? mat.GetFloat(P4) : 0.9f;
            _b5 = mat.HasProperty(P5) ? mat.GetFloat(P5) : 0.13f;
            _b6 = mat.HasProperty(P6) ? mat.GetFloat(P6) : 0f;
            _b8 = mat.HasProperty(P8) ? mat.GetFloat(P8) : 0.05f;
            _b9 = mat.HasProperty(P9) ? mat.GetFloat(P9) : 0.3f;
            _smooth = mat.HasProperty(SmoothnessId) ? mat.GetFloat(SmoothnessId) : 0.5f;
            _cached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (meshRenderer != null)
            {
                CacheMeshDefaults();
                _mpb ??= new MaterialPropertyBlock();
                meshRenderer.GetPropertyBlock(_mpb);
                _mpb.SetFloat(P2, Mathf.Lerp(_b2 * 2f, _b2 * 0.28f, t));
                _mpb.SetFloat(P3, Mathf.Lerp(_b3 * 0.6f, _b3 * 1.15f, t));
                _mpb.SetFloat(P4, Mathf.Lerp(_b4 * 1.9f, _b4 * 0.3f, t));
                _mpb.SetFloat(P5, Mathf.Lerp(_b5 * 0.38f, _b5 * 1.6f, t));
                _mpb.SetFloat(P6, Mathf.Lerp(_b6, _b6 + 0.04f, t));
                _mpb.SetFloat(P8, Mathf.Lerp(_b8 * 1.8f, _b8 * 0.25f, t));
                _mpb.SetFloat(P9, Mathf.Lerp(_b9 * 0.5f, _b9 * 1.45f, t));
                _mpb.SetFloat(SmoothnessId, Mathf.Lerp(0.16f, Mathf.Min(0.96f, _smooth + 0.28f), t));
                meshRenderer.SetPropertyBlock(_mpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxSphereRadiusLower, Mathf.Lerp(5.2f, 10.5f, t));
                visualEffect.SetFloat(VfxMaxLifeTime, Mathf.Lerp(0.62f, 1.28f, t));
                visualEffect.SetFloat(VfxAttractionSpeed, Mathf.Lerp(0.14f, 0.42f, t));
                visualEffect.SetFloat(VfxParticleSizeCn, Mathf.Lerp(0.04f, 0.13f, t));
                visualEffect.SetFloat(VfxStickForce, Mathf.Lerp(0.45f, 1.65f, t));
                visualEffect.SetFloat(VfxStickDistance, Mathf.Lerp(22f, 9f, t));
                visualEffect.SetFloat(VfxAttractionForce, Mathf.Lerp(0.35f, 1.85f, t));
                visualEffect.SetFloat(VfxMinSize, Mathf.Lerp(-0.22f, -0.06f, t));
                visualEffect.SetFloat(VfxWaveFrequency, Mathf.Lerp(0.12f, 0.38f, t));
                visualEffect.SetFloat(VfxBeamSize, Mathf.Lerp(0f, 3.8f, t));
                visualEffect.SetFloat(VfxSpawnRate, Mathf.Lerp(10f, 34f, t));
                visualEffect.SetFloat(VfxMaxSize, Mathf.Lerp(-0.1f, 0.02f, t));
                visualEffect.SetFloat(VfxSphereRadiusUpper, Mathf.Lerp(0.85f, 1.95f, t));

                var wLo = new Vector2(1.4f, 5.2f);
                var wHi = new Vector2(3.8f, 11.5f);
                Vector2 wv = Vector2.Lerp(wLo, wHi, t);
                visualEffect.SetVector4(VfxWaveIntensity, new Vector4(wv.x, wv.y, 0f, 0f));
            }
        }

        #endregion
    }
}
```

- [ ] **Step 2: Inspector** — `meshRenderer` → 根 `A4`；`visualEffect` → 子 `P1 1`。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/A4ShapeController.cs Assets/Prefabs/QuestionShapes/A4.prefab
git commit -m "feat(GuideQuestions): implement A4ShapeController mesh and VFX floats"
```

---

### Task 10: D1ShapeController（仅 VFX）

**Files:**
- Modify: `MotionShader/D1ShapeController.cs`

- [ ] **Step 1: 完整替换 `D1ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class D1ShapeController : BaseShapeController
    {
        #region D1ShapeController

        private static readonly int ParticlesRate = Shader.PropertyToID("ParticlesRate");
        private static readonly int BeamDarkSize = Shader.PropertyToID("BeamDarkSize");
        private static readonly int CircleSize = Shader.PropertyToID("CircleSize");
        private static readonly int ParticlesSize = Shader.PropertyToID("ParticlesSize");
        private static readonly int BeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int SwirlSize = Shader.PropertyToID("SwirlSize");
        private static readonly int Color02Id = Shader.PropertyToID("Color02");
        private static readonly int ColorId = Shader.PropertyToID("Color");

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(ParticlesRate, Mathf.Lerp(0.85f, 3.6f, t));
            visualEffect.SetFloat(BeamDarkSize, Mathf.Lerp(-14f, -6f, t));
            visualEffect.SetFloat(CircleSize, Mathf.Lerp(1.85f, 4.6f, t));
            visualEffect.SetFloat(ParticlesSize, Mathf.Lerp(0.1f, 0.28f, t));
            visualEffect.SetFloat(BeamSize, Mathf.Lerp(1.6f, 3.8f, t));
            visualEffect.SetFloat(SwirlSize, Mathf.Lerp(1.8f, 4.2f, t));

            var cLo = new Vector4(0.12f, 0.28f, 1.05f, 1f);
            var cHi = new Vector4(0.35f, 0.65f, 2.45f, 1f);
            var c2Lo = new Vector4(0.01f, 0.55f, 3.2f, 1f);
            var c2Hi = new Vector4(0.06f, 1.15f, 6.2f, 1f);
            visualEffect.SetVector4(ColorId, Vector4.Lerp(cLo, cHi, t));
            visualEffect.SetVector4(Color02Id, Vector4.Lerp(c2Lo, c2Hi, t));
        }

        #endregion
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/D1ShapeController.cs Assets/Prefabs/QuestionShapes/D1.prefab
git commit -m "feat(GuideQuestions): implement D1ShapeController VFX"
```

---

### Task 11: D2ShapeController（仅 VFX；跳过 AnimationCurve）

**Files:**
- Modify: `MotionShader/D2ShapeController.cs`

- [ ] **Step 1: 完整替换 `D2ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class D2ShapeController : BaseShapeController
    {
        #region D2ShapeController

        private static readonly int BeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int TrailsSize = Shader.PropertyToID("TrailsSize");
        private static readonly int TrailsLifetime = Shader.PropertyToID("TrailsLifetime");
        private static readonly int TrailsTurbulence = Shader.PropertyToID("TrailsTurbulence");
        private static readonly int SmokeSize = Shader.PropertyToID("SmokeSize");
        private static readonly int TrailsFrequency = Shader.PropertyToID("TrailsFrequency");
        private static readonly int SpawnRate = Shader.PropertyToID("SpawnRate");
        private static readonly int CirclesSize = Shader.PropertyToID("CirclesSize");
        private static readonly int CirclesSpawnRate = Shader.PropertyToID("CirclesSpawnRate");
        private static readonly int CirclesLifetime = Shader.PropertyToID("CirclesLifetime");
        private static readonly int ColorId = Shader.PropertyToID("Color");

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(BeamSize, Mathf.Lerp(-4.2f, -1.2f, t));
            visualEffect.SetFloat(TrailsSize, Mathf.Lerp(0.08f, 0.26f, t));
            visualEffect.SetFloat(TrailsLifetime, Mathf.Lerp(0.22f, 0.52f, t));
            visualEffect.SetFloat(TrailsTurbulence, Mathf.Lerp(0.12f, 0.38f, t));
            visualEffect.SetFloat(SmokeSize, Mathf.Lerp(0f, 4f, t));
            visualEffect.SetFloat(TrailsFrequency, Mathf.Lerp(7f, 17f, t));
            visualEffect.SetFloat(SpawnRate, Mathf.Lerp(14f, 34f, t));
            visualEffect.SetFloat(CirclesSize, Mathf.Lerp(3.2f, 7f, t));
            visualEffect.SetFloat(CirclesSpawnRate, Mathf.Lerp(2.8f, 6.2f, t));
            visualEffect.SetFloat(CirclesLifetime, Mathf.Lerp(0.95f, 1.85f, t));

            var cLo = new Vector4(0.65f, 0.15f, 2.1f, 1f);
            var cHi = new Vector4(2.1f, 0.55f, 5.2f, 1f);
            visualEffect.SetVector4(ColorId, Vector4.Lerp(cLo, cHi, t));
        }

        #endregion
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/D2ShapeController.cs Assets/Prefabs/QuestionShapes/D2.prefab
git commit -m "feat(GuideQuestions): implement D2ShapeController VFX"
```

---

### Task 12: D3ShapeController（根外层 + D3inner 内层 + 子 VFX）

**Files:**
- Modify: `MotionShader/D3ShapeController.cs`
- Prefab: 根 `D3` `MeshRenderer`（`D3.mat`）；子 `D3inner` `MeshRenderer`（`D3-inner.mat`）；子物体 `D3`（第二个节点）上 `VisualEffect`

- [ ] **Step 1: 完整替换 `D3ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class D3ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            CacheOuterDefaults();
            CacheInnerDefaults();
        }

        #endregion

        #region D3ShapeController

        private static readonly int OutNoiseShapeId = Shader.PropertyToID("_OutNoiseShape");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int ScrollSpeedId = Shader.PropertyToID("_scrollSpeed");
        private static readonly int BorderSizeId = Shader.PropertyToID("_BorderSize");
        private static readonly int DistortionSpeedId = Shader.PropertyToID("_DistortionSpeed");
        private static readonly int SurfaceMovementSpeedId = Shader.PropertyToID("_SurfaceMovementSpeed");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private static readonly int VfxCircleSize = Shader.PropertyToID("CircleSize");
        private static readonly int VfxBeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int VfxBeamDarkSize = Shader.PropertyToID("BeamDarkSize");
        private static readonly int VfxSwirlsSize = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxParticlesSpawnRate = Shader.PropertyToID("ParticlesSpawnRate");
        private static readonly int VfxNoiseParticlesSize = Shader.PropertyToID("NoiseParticlesSize");
        private static readonly int VfxParticlesSize = Shader.PropertyToID("ParticlesSize");
        private static readonly int VfxNoiseParticlesColor = Shader.PropertyToID("NoiseParticlesColor");
        private static readonly int VfxNoiseParticlesSpawnRate = Shader.PropertyToID("NoiseParticlesSpawnRate");

        [SerializeField] private MeshRenderer outerMeshRenderer;
        [SerializeField] private MeshRenderer innerMeshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _outerMpb;
        private MaterialPropertyBlock _innerMpb;

        private bool _outerCached;
        private float _oShape = 4.39f;
        private float _oNoise = -0.8f;
        private float _oScroll = -0.19f;
        private float _oBorder = 4.15f;
        private float _oDist = 0.93f;
        private float _oSurf = 0.42f;
        private float _oSmooth = 0.5f;

        private bool _innerCached;
        private Color _innerBase = Color.white;
        private Color _innerEmit = Color.black;
        private float _innerSmooth = 0.609f;

        private void CacheOuterDefaults()
        {
            if (_outerCached || outerMeshRenderer == null)
                return;
            var m = outerMeshRenderer.sharedMaterial;
            if (m == null)
                return;
            if (m.HasProperty(OutNoiseShapeId)) _oShape = m.GetFloat(OutNoiseShapeId);
            if (m.HasProperty(NoiseScaleId)) _oNoise = m.GetFloat(NoiseScaleId);
            if (m.HasProperty(ScrollSpeedId)) _oScroll = m.GetFloat(ScrollSpeedId);
            if (m.HasProperty(BorderSizeId)) _oBorder = m.GetFloat(BorderSizeId);
            if (m.HasProperty(DistortionSpeedId)) _oDist = m.GetFloat(DistortionSpeedId);
            if (m.HasProperty(SurfaceMovementSpeedId)) _oSurf = m.GetFloat(SurfaceMovementSpeedId);
            if (m.HasProperty(SmoothnessId)) _oSmooth = m.GetFloat(SmoothnessId);
            _outerCached = true;
        }

        private void CacheInnerDefaults()
        {
            if (_innerCached || innerMeshRenderer == null)
                return;
            var m = innerMeshRenderer.sharedMaterial;
            if (m == null)
                return;
            if (m.HasProperty(BaseColorId)) _innerBase = m.GetColor(BaseColorId);
            if (m.HasProperty(EmissionColorId)) _innerEmit = m.GetColor(EmissionColorId);
            if (m.HasProperty(SmoothnessId)) _innerSmooth = m.GetFloat(SmoothnessId);
            _innerCached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (outerMeshRenderer != null)
            {
                CacheOuterDefaults();
                _outerMpb ??= new MaterialPropertyBlock();
                outerMeshRenderer.GetPropertyBlock(_outerMpb);
                _outerMpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(_oShape * 0.55f, _oShape * 1.35f, t));
                _outerMpb.SetFloat(NoiseScaleId, Mathf.Lerp(_oNoise * 0.5f, Mathf.Min(-0.05f, _oNoise * 1.2f), t));
                _outerMpb.SetFloat(ScrollSpeedId, Mathf.Lerp(_oScroll * 0.4f, _oScroll * 1.5f, t));
                _outerMpb.SetFloat(BorderSizeId, Mathf.Lerp(_oBorder * 0.65f, _oBorder * 1.28f, t));
                _outerMpb.SetFloat(DistortionSpeedId, Mathf.Lerp(_oDist * 0.45f, _oDist * 1.45f, t));
                _outerMpb.SetFloat(SurfaceMovementSpeedId, Mathf.Lerp(_oSurf * 0.5f, _oSurf * 1.4f, t));
                _outerMpb.SetFloat(SmoothnessId, Mathf.Lerp(0.14f, Mathf.Min(0.92f, _oSmooth + 0.32f), t));
                outerMeshRenderer.SetPropertyBlock(_outerMpb);
            }

            if (innerMeshRenderer != null)
            {
                CacheInnerDefaults();
                _innerMpb ??= new MaterialPropertyBlock();
                innerMeshRenderer.GetPropertyBlock(_innerMpb);
                float emitMul = Mathf.Lerp(0.35f, 1.65f, t);
                float baseMul = Mathf.Lerp(0.75f, 1.15f, t);
                _innerMpb.SetColor(BaseColorId, _innerBase * baseMul);
                _innerMpb.SetColor(EmissionColorId, _innerEmit * emitMul);
                _innerMpb.SetFloat(SmoothnessId, Mathf.Lerp(0.18f, Mathf.Min(0.95f, _innerSmooth + 0.25f), t));
                innerMeshRenderer.SetPropertyBlock(_innerMpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxCircleSize, Mathf.Lerp(0f, 5.5f, t));
                visualEffect.SetFloat(VfxBeamSize, Mathf.Lerp(0f, 6f, t));
                visualEffect.SetFloat(VfxBeamDarkSize, Mathf.Lerp(0f, 5f, t));
                visualEffect.SetFloat(VfxSwirlsSize, Mathf.Lerp(0f, 7f, t));
                visualEffect.SetFloat(VfxParticlesSpawnRate, Mathf.Lerp(0.55f, 2.05f, t));
                visualEffect.SetFloat(VfxNoiseParticlesSize, Mathf.Lerp(0.015f, 0.055f, t));
                visualEffect.SetFloat(VfxParticlesSize, Mathf.Lerp(0.55f, 1.35f, t));
                visualEffect.SetInt(VfxNoiseParticlesSpawnRate, Mathf.RoundToInt(Mathf.Lerp(4200f, 9800f, t)));

                var ncLo = new Vector4(0.05f, 0f, 1.15f, 1f);
                var ncHi = new Vector4(0.22f, 0.08f, 3.2f, 1f);
                visualEffect.SetVector4(VfxNoiseParticlesColor, Vector4.Lerp(ncLo, ncHi, t));
            }
        }

        #endregion
    }
}
```

- [ ] **Step 2: Inspector** — `outerMeshRenderer` → 根 `D3`；`innerMeshRenderer` → `D3inner`；`visualEffect` → **子级**名为 `D3` 且带 `VisualEffect` 的物体（与根同名之粒子节点）。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/D3ShapeController.cs Assets/Prefabs/QuestionShapes/D3.prefab
git commit -m "feat(GuideQuestions): implement D3ShapeController meshes and VFX"
```

---

### Task 13: D4ShapeController（仅 VFX；`WaveIntensity` 为 Vector2 暴露参数，2021.3 用 `SetVector4` 写入 xy）

**Files:**
- Modify: `MotionShader/D4ShapeController.cs`

- [ ] **Step 1: 完整替换 `D4ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class D4ShapeController : BaseShapeController
    {
        #region D4ShapeController

        private static readonly int BeamIntensity = Shader.PropertyToID("BeamIntensity");
        private static readonly int BeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int WaveFrequency = Shader.PropertyToID("WaveFrequency");
        private static readonly int MaxSize = Shader.PropertyToID("MaxSize");
        private static readonly int WaveIntensity = Shader.PropertyToID("WaveIntensity");

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(BeamIntensity, Mathf.Lerp(0.015f, 0.075f, t));
            visualEffect.SetFloat(BeamSize, Mathf.Lerp(3.2f, 7.8f, t));
            visualEffect.SetFloat(WaveFrequency, Mathf.Lerp(1.35f, 3.1f, t));
            visualEffect.SetFloat(MaxSize, Mathf.Lerp(0.015f, 0.045f, t));

            var wLo = new Vector2(2.8f, 8.5f);
            var wHi = new Vector2(5.8f, 14.5f);
            Vector2 wv = Vector2.Lerp(wLo, wHi, t);
            visualEffect.SetVector4(WaveIntensity, new Vector4(wv.x, wv.y, 0f, 0f));
        }

        #endregion
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/D4ShapeController.cs Assets/Prefabs/QuestionShapes/D4.prefab
git commit -m "feat(GuideQuestions): implement D4ShapeController VFX"
```

---

### Part 2 自检

- 每个 Task 均含可编译的完整类定义与 Prefab 绑定说明。
- `A4` 未运行时写入 Gradient `Color`；`D2` 未写入 `圆圈向内或向外` AnimationCurve。
- `D3` 使用 `SetInt` 写入 `NoiseParticlesSpawnRate`。
