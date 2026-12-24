# GuideQuestions ShapeController 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将 `GuideQuestions` 场景中 12 道题对应的 `*ShapeController.ChangeValue` 从占位 `Debug.Log` 改为按预制体真实材质/VFX 暴露参数驱动，插值语义为 **左文案极点 (t=0) ↔ 右文案极点 (t=1)**，`value∈[-4,4]` 归一化为 `t`（见设计 spec）。

**架构:** 新增静态归一化辅助类；每个 `*ShapeController` 保留独立脚本与 `[SerializeField]` 引用（与 `Q1ShapeController` 一致），在 `ChangeValue` 内对 **Float / Vector2 / Vector4 / Int** 等可在运行时写入的 VFX 暴露项及 **MeshRenderer + MaterialPropertyBlock** 进行 `Mathf.Lerp` / `Vector4.Lerp`。不在首版运行时修改 VFX **Gradient**（如 `A4` 的 `Color` gradient）、**AnimationCurve**、**Texture** 引用；这些保持预制体默认值。

**技术栈:** Unity 202x，URP，Shader Graph 材质，`UnityEngine.VFX.VisualEffect`，`MaterialPropertyBlock`。

**测试说明:** 工程中未包含针对 VFX 的 Edit Mode 测试程序集；验证方式为 **Unity Editor 手动拖动各题 Slider**，确认 `-4`/`+4` 无报错、过渡平滑；不要求新增 PlayMode 自动化测试。

---

## 文件结构（将创建 / 修改）

| 路径 | 职责 |
|------|------|
| `Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/GuideQuestionsShapeInterpolation.cs` | `NormalizedT(int)` 与常量 `-4`/`+4` |
| `Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/P1ShapeController.cs` … `D4ShapeController.cs` | 各题视觉驱动（替换占位实现） |
| `Assets/Prefabs/QuestionShapes/*.prefab`（按需） | 为各根物体上 `*ShapeController` **拖拽赋值** `MeshRenderer` / `VisualEffect` 引用（若当前为空） |

---

### Task 1: 归一化辅助类

**Files:**
- Create: `Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/GuideQuestionsShapeInterpolation.cs`

- [ ] **Step 1: 新增文件（完整源码）**

```csharp
using UnityEngine;

namespace Components
{
    /// <summary>
    /// 引导题滑块 [-4, 4] → [0, 1]，用于左/右文案极点之间插值。
    /// </summary>
    public static class GuideQuestionsShapeInterpolation
    {
        public const float ValueMin = -4f;
        public const float ValueMax = 4f;

        public static float NormalizedT(int value)
        {
            int clamped = Mathf.Clamp(value, (int)ValueMin, (int)ValueMax);
            return Mathf.InverseLerp(ValueMin, ValueMax, clamped);
        }
    }
}
```

- [ ] **Step 2: 在 Unity 中刷新脚本编译**

打开 Unity Editor，等待脚本编译完成；Console 无 CS 错误。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/GuideQuestionsShapeInterpolation.cs
git commit -m "feat(GuideQuestions): add slider normalization helper for shape controllers"
```

---

### Task 2: P1ShapeController（P1.prefab：外层球体 + 根 VFX）

**Files:**
- Modify: `Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/P1ShapeController.cs`
- Ref: 材质 `Assets/Materials/P-1-out.mat`（`_OutNoiseShape`, `_NoiseScale`, `_scrollSpeed`, `_BorderSize`, `_DistortionSpeed`, `_Smoothness`, `_Metallic` 等）
- Ref: 预制体 `Assets/Prefabs/QuestionShapes/P1.prefab`（根 `VisualEffect` 暴露：`ParticlesRate`, `ParticlesSize`, `SwirlsSize`, `HalfCirclesSize`, `BeamSize`, `BeamDarkSize`, `Color`, `Color02`）

- [ ] **Step 1: 用以下完整类替换 `P1ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P1ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            CacheMeshDefaults();
        }

        #endregion

        #region P1ShapeController

        private static readonly int OutNoiseShapeId = Shader.PropertyToID("_OutNoiseShape");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int ScrollSpeedId = Shader.PropertyToID("_scrollSpeed");
        private static readonly int BorderSizeId = Shader.PropertyToID("_BorderSize");
        private static readonly int DistortionSpeedId = Shader.PropertyToID("_DistortionSpeed");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");

        private static readonly int VfxParticlesRate = Shader.PropertyToID("ParticlesRate");
        private static readonly int VfxParticlesSize = Shader.PropertyToID("ParticlesSize");
        private static readonly int VfxSwirlsSize = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxHalfCirclesSize = Shader.PropertyToID("HalfCirclesSize");
        private static readonly int VfxBeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int VfxBeamDarkSize = Shader.PropertyToID("BeamDarkSize");
        private static readonly int VfxColor = Shader.PropertyToID("Color");
        private static readonly int VfxColor02 = Shader.PropertyToID("Color02");

        [SerializeField] private MeshRenderer outerMeshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _outerMpb;
        private bool _meshDefaultsCached;
        private float _baseOutNoise = 6.24f;
        private float _baseNoiseScale = 0.48f;
        private float _baseScroll = 0.71f;
        private float _baseBorder = 2f;
        private float _baseDistortion = 0.25f;
        private float _baseSmoothness = 0.5f;
        private float _baseMetallic = 0f;

        private void CacheMeshDefaults()
        {
            if (_meshDefaultsCached || outerMeshRenderer == null)
                return;
            var mat = outerMeshRenderer.sharedMaterial;
            if (mat == null)
                return;
            if (mat.HasProperty(OutNoiseShapeId)) _baseOutNoise = mat.GetFloat(OutNoiseShapeId);
            if (mat.HasProperty(NoiseScaleId)) _baseNoiseScale = mat.GetFloat(NoiseScaleId);
            if (mat.HasProperty(ScrollSpeedId)) _baseScroll = mat.GetFloat(ScrollSpeedId);
            if (mat.HasProperty(BorderSizeId)) _baseBorder = mat.GetFloat(BorderSizeId);
            if (mat.HasProperty(DistortionSpeedId)) _baseDistortion = mat.GetFloat(DistortionSpeedId);
            if (mat.HasProperty(SmoothnessId)) _baseSmoothness = mat.GetFloat(SmoothnessId);
            if (mat.HasProperty(MetallicId)) _baseMetallic = mat.GetFloat(MetallicId);
            _meshDefaultsCached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (outerMeshRenderer != null)
            {
                CacheMeshDefaults();
                _outerMpb ??= new MaterialPropertyBlock();
                outerMeshRenderer.GetPropertyBlock(_outerMpb);
                float calm = 0.55f;
                float agitated = 1.35f;
                _outerMpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(_baseOutNoise * calm, _baseOutNoise * agitated, t));
                _outerMpb.SetFloat(NoiseScaleId, Mathf.Lerp(_baseNoiseScale * 0.45f, _baseNoiseScale * 1.25f, t));
                _outerMpb.SetFloat(ScrollSpeedId, Mathf.Lerp(_baseScroll * 0.35f, _baseScroll * 1.5f, t));
                _outerMpb.SetFloat(BorderSizeId, Mathf.Lerp(_baseBorder * 0.7f, _baseBorder * 1.8f, t));
                _outerMpb.SetFloat(DistortionSpeedId, Mathf.Lerp(_baseDistortion * 0.4f, _baseDistortion * 1.8f, t));
                _outerMpb.SetFloat(SmoothnessId, Mathf.Lerp(0.12f, Mathf.Min(0.98f, _baseSmoothness + 0.35f), t));
                _outerMpb.SetFloat(MetallicId, Mathf.Lerp(_baseMetallic, Mathf.Min(0.55f, _baseMetallic + 0.45f), t));
                outerMeshRenderer.SetPropertyBlock(_outerMpb);
            }

            if (visualEffect != null)
            {
                Vector4 c0Lo = new Vector4(0.55f, 0.75f, 0.28f, 1f);
                Vector4 c0Hi = new Vector4(1.36f, 1.83f, 0.58f, 1f);
                Vector4 c1Lo = new Vector4(2.2f, 2.0f, 0.35f, 1f);
                Vector4 c1Hi = new Vector4(10.98f, 9.47f, 0.92f, 1f);

                visualEffect.SetFloat(VfxParticlesRate, Mathf.Lerp(30f, 88f, t));
                visualEffect.SetFloat(VfxParticlesSize, Mathf.Lerp(0.28f, 0.72f, t));
                visualEffect.SetFloat(VfxSwirlsSize, Mathf.Lerp(3.2f, 9.2f, t));
                visualEffect.SetFloat(VfxHalfCirclesSize, Mathf.Lerp(0f, 4.5f, t));
                visualEffect.SetFloat(VfxBeamSize, Mathf.Lerp(3.5f, 8.5f, t));
                visualEffect.SetFloat(VfxBeamDarkSize, Mathf.Lerp(2.2f, 6.2f, t));
                visualEffect.SetVector4(VfxColor, Vector4.Lerp(c0Lo, c0Hi, t));
                visualEffect.SetVector4(VfxColor02, Vector4.Lerp(c1Lo, c1Hi, t));
            }
        }

        #endregion
    }
}
```

- [ ] **Step 2: Inspector 绑定**

在 `P1.prefab` 上：将 **子物体** `outSphere P1` 的 `MeshRenderer` 拖到 `outerMeshRenderer`；将根物体 `VisualEffect` 拖到 `visualEffect`。

- [ ] **Step 3: 运行验证**

打开 `GuideQuestions` 场景，拖动 Question (1) 滑块，Console 无错误。

- [ ] **Step 4: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/P1ShapeController.cs Assets/Prefabs/QuestionShapes/P1.prefab
git commit -m "feat(GuideQuestions): implement P1ShapeController MPB and VFX lerp"
```

---

### Task 3: P2ShapeController（双球材质 + 等离子 VFX）

**Files:**
- Modify: `Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/P2ShapeController.cs`
- Ref: `P-2-out.mat`, `P-2-inner.mat`（与 P1 外层同类 Shader 属性集）
- Ref: `P2.prefab` — `SpawnRate`, `StickDistance`, `StickForce`, `AttractionForce`, `AtrractionSpeed`, `ConformSphere`, `MinLifeTime`, `MaxLifeTime`, `sphereRadius`（`TbDrag` 未 override，勿写）

- [ ] **Step 1: 完整替换 `P2ShapeController.cs`**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P2ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            CacheOuterDefaults();
            CacheInnerDefaults();
        }

        #endregion

        #region P2ShapeController

        private static readonly int OutNoiseShapeId = Shader.PropertyToID("_OutNoiseShape");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int ScrollSpeedId = Shader.PropertyToID("_scrollSpeed");
        private static readonly int BorderSizeId = Shader.PropertyToID("_BorderSize");
        private static readonly int DistortionSpeedId = Shader.PropertyToID("_DistortionSpeed");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        private static readonly int VfxSpawnRate = Shader.PropertyToID("SpawnRate");
        private static readonly int VfxStickDistance = Shader.PropertyToID("StickDistance");
        private static readonly int VfxStickForce = Shader.PropertyToID("StickForce");
        private static readonly int VfxAttractionForce = Shader.PropertyToID("AttractionForce");
        private static readonly int VfxAttractionSpeed = Shader.PropertyToID("AtrractionSpeed");
        private static readonly int VfxConformSphere = Shader.PropertyToID("ConformSphere");
        private static readonly int VfxMinLife = Shader.PropertyToID("MinLifeTime");
        private static readonly int VfxMaxLife = Shader.PropertyToID("MaxLifeTime");
        private static readonly int VfxSphereRadius = Shader.PropertyToID("sphereRadius");

        [SerializeField] private MeshRenderer outerMeshRenderer;
        [SerializeField] private MeshRenderer innerMeshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _outerMpb;
        private MaterialPropertyBlock _innerMpb;

        private bool _outerCached;
        private float _oShape = 7.98f;
        private float _oNoise = 0.48f;
        private float _oScroll = 0.71f;
        private float _oBorder = 4.15f;
        private float _oDist = 0.25f;
        private float _oSmooth = 0.5f;

        private bool _innerCached;
        private float _iShape = 7.98f;
        private float _iNoise = 0.48f;
        private float _iScroll = 0.71f;
        private float _iBorder = 4.15f;
        private float _iDist = 0.25f;
        private float _iSmooth = 0.5f;

        private void CacheOuterDefaults()
        {
            if (_outerCached || outerMeshRenderer == null) return;
            var m = outerMeshRenderer.sharedMaterial;
            if (m == null) return;
            if (m.HasProperty(OutNoiseShapeId)) _oShape = m.GetFloat(OutNoiseShapeId);
            if (m.HasProperty(NoiseScaleId)) _oNoise = m.GetFloat(NoiseScaleId);
            if (m.HasProperty(ScrollSpeedId)) _oScroll = m.GetFloat(ScrollSpeedId);
            if (m.HasProperty(BorderSizeId)) _oBorder = m.GetFloat(BorderSizeId);
            if (m.HasProperty(DistortionSpeedId)) _oDist = m.GetFloat(DistortionSpeedId);
            if (m.HasProperty(SmoothnessId)) _oSmooth = m.GetFloat(SmoothnessId);
            _outerCached = true;
        }

        private void CacheInnerDefaults()
        {
            if (_innerCached || innerMeshRenderer == null) return;
            var m = innerMeshRenderer.sharedMaterial;
            if (m == null) return;
            if (m.HasProperty(OutNoiseShapeId)) _iShape = m.GetFloat(OutNoiseShapeId);
            if (m.HasProperty(NoiseScaleId)) _iNoise = m.GetFloat(NoiseScaleId);
            if (m.HasProperty(ScrollSpeedId)) _iScroll = m.GetFloat(ScrollSpeedId);
            if (m.HasProperty(BorderSizeId)) _iBorder = m.GetFloat(BorderSizeId);
            if (m.HasProperty(DistortionSpeedId)) _iDist = m.GetFloat(DistortionSpeedId);
            if (m.HasProperty(SmoothnessId)) _iSmooth = m.GetFloat(SmoothnessId);
            _innerCached = true;
        }

        private static void ApplySphereStyle(MeshRenderer r, MaterialPropertyBlock mpb, float t,
            float baseShape, float baseNoise, float baseScroll, float baseBorder, float baseDist, float baseSmooth)
        {
            r.GetPropertyBlock(mpb);
            mpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(baseShape * 0.5f, baseShape * 1.28f, t));
            mpb.SetFloat(NoiseScaleId, Mathf.Lerp(baseNoise * 0.4f, baseNoise * 1.35f, t));
            mpb.SetFloat(ScrollSpeedId, Mathf.Lerp(Mathf.Abs(baseScroll) * 0.25f, Mathf.Abs(baseScroll) * 1.45f, t) * Mathf.Sign(baseScroll == 0 ? 1f : baseScroll));
            mpb.SetFloat(BorderSizeId, Mathf.Lerp(baseBorder * 0.55f, baseBorder * 1.35f, t));
            mpb.SetFloat(DistortionSpeedId, Mathf.Lerp(baseDist * 0.35f, baseDist * 1.65f, t));
            mpb.SetFloat(SmoothnessId, Mathf.Lerp(0.1f, Mathf.Min(0.95f, baseSmooth + 0.38f), t));
            r.SetPropertyBlock(mpb);
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (outerMeshRenderer != null)
            {
                CacheOuterDefaults();
                _outerMpb ??= new MaterialPropertyBlock();
                ApplySphereStyle(outerMeshRenderer, _outerMpb, t, _oShape, _oNoise, _oScroll, _oBorder, _oDist, _oSmooth);
            }

            if (innerMeshRenderer != null)
            {
                CacheInnerDefaults();
                _innerMpb ??= new MaterialPropertyBlock();
                ApplySphereStyle(innerMeshRenderer, _innerMpb, t * 0.92f, _iShape, _iNoise, _iScroll, _iBorder, _iDist, _iSmooth);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxSpawnRate, Mathf.Lerp(8f, 42f, t));
                visualEffect.SetFloat(VfxStickDistance, Mathf.Lerp(0.14f, 0.05f, t));
                visualEffect.SetFloat(VfxStickForce, Mathf.Lerp(1.2f, 4.4f, t));
                visualEffect.SetFloat(VfxAttractionForce, Mathf.Lerp(2.2f, 6.5f, t));
                visualEffect.SetFloat(VfxAttractionSpeed, Mathf.Lerp(0.85f, 2.8f, t));
                visualEffect.SetFloat(VfxConformSphere, Mathf.Lerp(1.6f, 3.8f, t));
                visualEffect.SetFloat(VfxMinLife, Mathf.Lerp(0.09f, 0.03f, t));
                visualEffect.SetFloat(VfxMaxLife, Mathf.Lerp(0.75f, 0.48f, t));
                visualEffect.SetFloat(VfxSphereRadius, Mathf.Lerp(0.32f, 0.14f, t));
            }
        }

        #endregion
    }
}
```

- [ ] **Step 2: Inspector** — `plasma particles` 或外层球体 Renderer、`innerSphere` Renderer、根 `VisualEffect` 绑定到对应字段。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/P2ShapeController.cs Assets/Prefabs/QuestionShapes/P2.prefab
git commit -m "feat(GuideQuestions): implement P2ShapeController dual sphere and plasma VFX"
```

---

### Task 4: P3ShapeController（仅 VFX：`New float 1`, `Size`, `New float 2`）

**Files:**
- Modify: `MotionShader/P3ShapeController.cs`

- [ ] **Step 1: 完整替换**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P3ShapeController : BaseShapeController
    {
        #region P3ShapeController

        private static readonly int F1 = Shader.PropertyToID("New float 1");
        private static readonly int Sz = Shader.PropertyToID("Size");
        private static readonly int F2 = Shader.PropertyToID("New float 2");

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(F1, Mathf.Lerp(0.85f, 2.35f, t));
            visualEffect.SetFloat(Sz, Mathf.Lerp(0.95f, 2.05f, t));
            visualEffect.SetFloat(F2, Mathf.Lerp(1.35f, 3.45f, t));
        }

        #endregion
    }
}
```

- [ ] **Step 2: Prefab** — 根 `VisualEffect` 赋给 `visualEffect`。

- [ ] **Step 3: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/P3ShapeController.cs Assets/Prefabs/QuestionShapes/P3.prefab
git commit -m "feat(GuideQuestions): implement P3ShapeController VFX floats"
```

---

### Task 5: P4ShapeController（根 Mesh `P4.mat` + 子 VFX `SwirlsSize`/`HalfCirclesSize`）

**Files:**
- Modify: `MotionShader/P4ShapeController.cs`
- Ref: `Assets/Materials/P4.mat` — `_GradienNoise`, `_Voronoi`, `_Float`, `__2`, `__4`, `_Smoothness`, `_Speed` 等

- [ ] **Step 1: 完整替换**

```csharp
using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P4ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheDefaults();

        #endregion

        #region P4ShapeController

        private static readonly int GradienNoise = Shader.PropertyToID("_GradienNoise");
        private static readonly int Voronoi = Shader.PropertyToID("_Voronoi");
        private static readonly int FloatProp = Shader.PropertyToID("_Float");
        private static readonly int Underscore2 = Shader.PropertyToID("__2");
        private static readonly int Underscore4 = Shader.PropertyToID("__4");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        private static readonly int VfxSwirls = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxHalf = Shader.PropertyToID("HalfCirclesSize");

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private VisualEffect childVisualEffect;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _gn = -3.3f;
        private float _vor = 1.87f;
        private float _flt = 0.01f;
        private float _u2 = -1.88f;
        private float _u4 = 0.85f;
        private float _smooth = 0.5f;

        private void CacheDefaults()
        {
            if (_cached || meshRenderer == null) return;
            var m = meshRenderer.sharedMaterial;
            if (m == null) return;
            if (m.HasProperty(GradienNoise)) _gn = m.GetFloat(GradienNoise);
            if (m.HasProperty(Voronoi)) _vor = m.GetFloat(Voronoi);
            if (m.HasProperty(FloatProp)) _flt = m.GetFloat(FloatProp);
            if (m.HasProperty(Underscore2)) _u2 = m.GetFloat(Underscore2);
            if (m.HasProperty(Underscore4)) _u4 = m.GetFloat(Underscore4);
            if (m.HasProperty(SmoothnessId)) _smooth = m.GetFloat(SmoothnessId);
            _cached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (meshRenderer != null)
            {
                CacheDefaults();
                _mpb ??= new MaterialPropertyBlock();
                meshRenderer.GetPropertyBlock(_mpb);
                _mpb.SetFloat(GradienNoise, Mathf.Lerp(_gn + 1.1f, _gn - 0.9f, t));
                _mpb.SetFloat(Voronoi, Mathf.Lerp(_vor * 0.65f, _vor * 1.45f, t));
                _mpb.SetFloat(FloatProp, Mathf.Lerp(_flt * 2.5f, _flt * 0.35f, t));
                _mpb.SetFloat(Underscore2, Mathf.Lerp(_u2 * 0.5f, _u2 * 1.35f, t));
                _mpb.SetFloat(Underscore4, Mathf.Lerp(_u4 * 0.75f, _u4 * 1.25f, t));
                _mpb.SetFloat(SmoothnessId, Mathf.Lerp(0.18f, Mathf.Min(0.92f, _smooth + 0.28f), t));
                meshRenderer.SetPropertyBlock(_mpb);
            }

            if (childVisualEffect != null)
            {
                childVisualEffect.SetFloat(VfxSwirls, Mathf.Lerp(0f, 8.5f, t));
                childVisualEffect.SetFloat(VfxHalf, Mathf.Lerp(0f, 7f, t));
            }
        }

        #endregion
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add Assets/PortraitV3/Scripts/Scenes/GuideQuestions/Components/MotionShader/P4ShapeController.cs Assets/Prefabs/QuestionShapes/P4.prefab
git commit -m "feat(GuideQuestions): implement P4ShapeController mesh and child VFX"
```

---

### Task 6～13（完整源码）

**见同目录 Part 2：** [`2026-05-03-guidequestions-shapecontrollers-part2.md`](2026-05-03-guidequestions-shapecontrollers-part2.md)  
内含 **A1ShapeController～D4ShapeController** 的可直接粘贴实现、Inspector 绑定说明与建议 commit 命令。

---

### 最终验证清单（全部 Task 完成后）

- [ ] `GuideQuestions` 场景运行，依次拖动 Question (1)～(12)，Console 无 NullReference / VFX 报错。
- [ ] 每题 `-4` 与 `+4` 视觉可区分（极点方向与左右文案一致）。
- [ ] `git status` 干净或仅剩有意修改。

---

## 计划自检（writing-plans Self-Review）

1. **Spec 覆盖：** Task 1～5（P1～P4）+ Part 2 中 Task 6～13（A1～A4、D1～D4）对应设计 spec 全部条目。  
2. **占位符：** Task 6～13 全文在 Part 2；无 “TBD / 稍后实现”。  

---

**Plan complete（Part 1 + Part 2）。**

**执行选项（writing-plans 要求）：**

1. **Subagent-Driven（推荐）** — 每 Task 派生子代理并在 Task 间复核。  
2. **Inline Execution** — 本会话用 executing-plans 按 Task 顺序实现并设检查点。

请选择 **1** 或 **2**；若优先一次性落地代码，回复 **2** 即可。
