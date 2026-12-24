# P1–P4 形状样式：`ChangeValue` 驱动（对齐 `cf0d9480`）

## 背景与目标

提交 `cf0d9480`（「P right」）通过修改材质与 `GuideQuestions.unity` 把 P1–P4 相关外观从「旧」切到「新」。业务要求改为：

- **`ChangeValue(-4)`**：与 **提交前**（`cf0d9480^`）一致的外观。
- **`ChangeValue(4)`**：与 **提交后**（`cf0d9480`）一致的外观。
- **中间档位**：在旧、新之间随 `GuideQuestionsShapeInterpolation.NormalizedT(value)` 线性插值，除非下文明确需要非线性。

已选资产策略 **A**：

- **磁盘材质与场景序列化**：回退到与 **`-4` / 提交前** 一致的基线，避免「资源已是新样式 + 运行时再叠一层」的双重叠加。
- **运行时**：仅用 `MaterialPropertyBlock` 与 `VisualEffect` API，在 `t ∈ [0,1]` 上从 **Old（提交前）** 插值到 **New（提交后）**。

参考实现应可对照 `git diff cf0d9480^..cf0d9480` 中下列文件的数值：

- `Assets/Materials/P-1-out.mat`
- `Assets/Materials/P-2-inner.mat`
- `Assets/Materials/P-2-out.mat`
- `Assets/Materials/P4.mat`
- `Assets/PortraitV3/Scenes/GuideQuestions.unity`（尤其 P4 子 VFX 的 `PropertySheet` 与其它在 diff 中出现的覆盖）

## 插值约定

- `float t = GuideQuestionsShapeInterpolation.NormalizedT(value);`
- **语义固定**：`t = 0` → Old（提交前），`t = 1` → New（提交后）。
- **float / Color / Vector**：分别使用 `Mathf.Lerp`、`Color.Lerp`、`Vector4.Lerp`（或分量 Lerp）。注意颜色 alpha 与 shader 语义一致。
- **与现有控制器逻辑的关系**：当前 `P1`/`P2`/`P4` 中基于「从 `sharedMaterial` 读 `_base` 再乘 calm/agitated」的插值，若与「Old/New 绝对值对齐」冲突，**以 Old/New 绝对插值为准**（可删除或改写冲突段），保证 `value == ±4` 时与提交前后一致；中间档允许在 Old/New 间线性过渡。

## P1：`P1ShapeController`

**材质** `P-1-out.mat`（外层）在提交中变化的字段（Old → New），应在 `ChangeValue` 经 MPB 写入（`Shader.PropertyToID` 名称与 mat 一致）：

| 类型 | 属性（示意名） | Old | New |
|------|----------------|-----|-----|
| float | `_` | 6.96 | 0 |
| float | `_Float` | 0.32 | 0.03 |
| float | `_VertexOffset` | -0.16 | 0 |
| float | `__1` | 1.22 | -0.01 |
| Color | `_BorderColor` | (0.70440245, 0.07518779, 0, 0) | (0.61420405, 1, 0.37421376, 0) |
| Color | `_Color` | (1, 0.24705881, 0.3923451, 1) | (0.77896154, 1, 0.24705881, 1) |
| Vector | `_scanlinspeed` | (0.85, 0.61, 0, 0) | (0.05, 0.03, 0, 0) |

未在该 diff 中改动的 float（如 `_OutNoiseShape`、`_NoiseScale`、`_scrollSpeed` 等）若仍由控制器调节：要么并入同一套 `t` 的 Old/New（若提交前后也有意区分），要么在资产回到 Old 后**仅对提交中未变的量保留可选强度曲线**——**默认原则**：凡 `cf0d9480` 中该材质有 diff 的项，一律走 Old/New；无 diff 的项保持 Old 基线下的现有行为或固定为 Old 值，避免破坏 `-4` 对齐。

**VFX**：若 `GuideQuestions.unity` 中绑定在 P1 上的 `VisualEffect` 在 `cf0d9480` 中有 `PropertySheet` / 渐变等变化，同样列出 Old/New，在 `ChangeValue` 中按 `t` 设置；与现有 `ParticlesRate`、`Color` 等逻辑冲突时，以 git 对齐为准合并或替换。

## P2：`P2ShapeController`

**外层** `P-2-out.mat` diff 摘要（Old → New）：

- float：`_BorderPower` 0.97 → 1.87；`_BorderSize` 4.15 → 2.62；`_DistortionSpeed` 0 → 0.34；`_NoiseScale` 0.48 → 0.37；`_OutNoiseShape` 0.2 → 0.74；`_scrollSpeed` 0.14 → 0.04。
- Color：`_BorderColor`、`_textColor` 等按 diff 全量 Lerp。

**内层** `P-2-inner.mat`：

- `_BaseColor`、`_Color`、`_EmissionColor` 按 diff 全量 Lerp。

`ApplySphereStyle` 需扩展或并行一层「样式对」插值，使 `t=0/1` 时与表内 Old/New 一致；内外层分别使用各自 Old/New 表。

**VFX**：若场景 diff 中有 P2 相关覆盖，同样纳入 `ChangeValue`。

## P3：`P3ShapeController`

该提交 **未** 修改 P3 专用 `.mat`。以 `git diff cf0d9480^..cf0d9480 -- Assets/PortraitV3/Scenes/GuideQuestions.unity` 为准，列出与 P3 所用 `VisualEffect` 相关的序列化变更（float / Vector / Gradient 等），在 `ChangeValue`（更新 `_sliderT`）与 `LateUpdate` 中定义：

- **样式**：由 `t` 在 Old/New 间插值（或等价：在 Old 基线上加 `t` 驱动的增量）。
- ** idle 呼吸**：保留现有正弦调制意图时，应保证 **`value == -4` 与 `value == 4` 时仍分别等于提交前后极点**（例如呼吸在极点的倍率为 1，或仅在中间档启用）；具体公式在实现计划中写死，避免极点漂移。

## P4：`P4ShapeController`

**材质** `P4.mat`（Old → New，摘自 diff）：

| 类型 | 属性 | Old | New |
|------|------|-----|-----|
| float | `_` | 1.86 | 18.26 |
| float | `_GradienNoise` | 0.71 | 3.19 |
| float | `_Voronoi` | -3.73 | 1.95 |
| float | `__2` | 0.73 | 6.07 |
| float | `__4` | 0.16 | 1.55 |
| Color | `_Color` | (0.9764706, 0.3136146, 0.05882355, 1) | (0.9764706, 0.05882355, 0.14746656, 1) |
| Vector | `_Speed` | (0, 0.29, 0, 0) | (0.3, 0.06, 0, 0) |

提交中 `_Float`、`_Smoothness` 若未出现在该 diff 片段，以完整 `git diff` 为准补表。

现有代码中对 `_GradienNoise`、`_Voronoi`、`__2`、`__4` 等基于缓存 `_gn`/`_vor` 的相对 Lerp，应改为或合并为 **对 Old/New 的 Lerp**，使磁盘基线为 Old 时，`t=1` 精确等于 New。

**子 VFX**：`GuideQuestions.unity` 在 `cf0d9480` 中为 P4 增加了 `m_PropertySheet` 中 float / Vector4f / NamedObject 等条目；实现时需将 **名称** 与 Unity 中 `Shader.PropertyToID` 或 VFX 暴露名对齐，在 `ChangeValue` 中按 `t` 写入。与现有 `SwirlsSize`、`HalfCirclesSize` 设置冲突时，以场景 diff 中的 Old/New 为准统一为一套 `t` 驱动逻辑。

## 资产与场景回退（策略 A）

1. **材质**：将 `P-1-out.mat`、`P-2-inner.mat`、`P-2-out.mat`、`P4.mat` 的序列化值恢复为 **`cf0d9480^`（提交前）**，作为编辑器默认与「未调用 `ChangeValue`」时的参考基线。
2. **`GuideQuestions.unity`**：移除或还原 `cf0d9480` 中为达成「新样式」而加入、且将由脚本在 `t=1` 重现的 **重复覆盖**（避免与运行时重复）；保留无法由脚本表达的引用关系变更（若有）。具体以 diff 逐条判断：**凡脚本在 `ChangeValue(4)` 会写的同一 `propertyPath`，不应在场景里再以「新值」固化**。
3. **初始化**：场景加载或题目激活时，应对绑定滑条当前值调用一次 `ChangeValue(currentValue)`（若已有流程则沿用），保证初始视觉与滑条一致。

## 验收标准

1. 在编辑器中，P1–P4 各物体在 **`ChangeValue(-4)`** 下与检出 **`cf0d9480^`** 后同场景同机位对比一致（允许极小浮点误差）。
2. **`ChangeValue(4)`** 下与检出 **`cf0d9480`** 一致。
3. **`ChangeValue(0)`** 为 Old/New 的中点（对各 Lerp 通道而言）。
4. 无「材质已是 New + MPB 再写 New」导致的过曝或双重叠加。

## 范围外

- 其它字母形状控制器（A/D/Q 等）不在此 spec 范围。
- 不改 `GuideQuestionsShapeInterpolation` 的 `[-4, 4]` 区间定义（除非产品另行要求）。

## 后续步骤

在用户确认本 spec 无修改后，使用 **writing-plans** 技能生成实现计划（含具体文件清单、P3/P4 场景 diff 逐条对照表与测试步骤），再进入编码。
