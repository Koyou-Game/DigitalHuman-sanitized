# GuideQuestions：各题 ShapeController / ChangeValue 设计说明

**日期**：2026-05-03  
**范围**：`GuideQuestions.unity` 中 12 道 `Question` 对应的 `*ShapeController`，及其预制体 `Assets/Prefabs/QuestionShapes/*.prefab`。

## 1. 场景与数据范围（已定稿）

- 12 道题共用 `Question.prefab`；`QuestionView` 将 Slider 固定为 **整数 -4～4**，故所有 `ChangeValue(int value)` 的合法输入一致。
- **题目 ↔ 控制器 ↔ 预制体**：

| Question | Controller | Prefab |
|----------|------------|--------|
| (1) | `P1ShapeController` | `QuestionShapes/P1.prefab` |
| (2) | `P2ShapeController` | `P2.prefab` |
| (3) | `P3ShapeController` | `P3.prefab` |
| (4) | `P4ShapeController` | `P4.prefab` |
| (5) | `A1ShapeController` | `A1.prefab` |
| (6) | `A2ShapeController` | `A2.prefab` |
| (7) | `A3ShapeController` | `A3.prefab` |
| (8) | `A4ShapeController` | `A4.prefab` |
| (9) | `D1ShapeController` | `D1.prefab` |
| (10) | `D2ShapeController` | `D2.prefab` |
| (11) | `D3ShapeController` | `D3.prefab` |
| (12) | `D4ShapeController` | `D4.prefab` |

## 2. 方案选定（已定稿）

- **方案 A**：每个 `*ShapeController` 单独实现；序列化引用该预制体上的 `MeshRenderer` / `VisualEffect` 等；材质使用 `MaterialPropertyBlock`，VFX 使用 `SetFloat` / `SetVector` 等写入已暴露参数。
- 代码风格参考 `Q1ShapeController.cs`（缓存、`PropertyToID`、`InverseLerp` 归一化等），但 **具体属性名必须以对应 QuestionShapes 预制体内真实材质 / VFX 暴露参数为准**，不得照搬 Q1 的资源特定 ID。

## 3. 语义与归一化（用户澄清）

- **`value` 表示答题在「左文案 ↔ 右文案」之间的倾向**，不是抽象的「全局强度单调变大」。
- 实现上仍将 slider 映射到插值权重 **`t ∈ [0, 1]`**：
  - `value = -4`（最偏 **左标签**）→ `t = 0`，视觉应对齐 **左极点** 的一组参数；
  - `value = +4`（最偏 **右标签**）→ `t = 1`，视觉应对齐 **右极点** 的一组参数；
  - 中间值为两极之间的 **混合**。
- 每一可控参数在 `ChangeValue` 中表现为 `Lerp(左极点, 右极点, t)`（或等价公式）。左右极点由美术预设决定：可以是「冷静↔兴奋」的一对外观，而不是「弱↔强」的单一强度轴。
- 若某参数在语义上只需单侧变化，仍应解释为「左极点 vs 右极点」在该维度上的取值（例如两侧相同则保持常数）。

## 4. 技术约束

- 空引用跳过；材质写入前可用 `HasProperty` 防御。
- 与 `Q1ShapeController` 类似：可在 `Awake` 缓存内层 / 基底颜色等默认值，再在极点间插值或缩放。
- 多 `MeshRenderer` 的预制体按主次分别指定映射，并在代码注释中说明。

## 5. 验证

- 编辑器中逐题拖动滑块：`-4` / `+4` 分别贴近左、右文案对应的视觉极点，中间平滑过渡；无异常日志与明显错误材质。

## 6. 后续步骤（流程）

- 用户确认本 spec 无误后，使用 **writing-plans** 产出实现计划，再进入编码实现（替换当前 `MotionShader` 下各 `*ShapeController` 的占位 `Debug.Log`）。
