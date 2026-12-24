# Ripple Spread（扩散速度）非常详细的接线说明

Ripple Spread 用来控制**波前往外扩的快慢**：数值越大，同一时间内波圈跑得越远；数值越小，扩散越慢。  
下面按「先加属性，再接进图里」一步步写。

---

## 一、在 Blackboard 里添加 Ripple Spread 属性

1. 打开你的 **Shader Graph**（例如 RippleSg、Ripple 2 等）。
2. 在左侧 **Blackboard** 窗口里：
   - 点 **「+」** 或右键空白处。
   - 选 ****Float**。
3. 新建出来的属性：
   - **名称**改成：`Ripple Spread`（或 `RippleSpread`，不要空格也行）。
   - **Reference** 建议设为：`_RippleSpread`（这样脚本才能用 `SetFloat("_RippleSpread", value)` 控制）。
   - **默认值**设为 **1**（1 = 默认速度）。
   - 需要范围的话，在 Inspector 里把 **Mode** 改成 **Range**，例如 **Min 0.1、Max 3**。
4. 确认 Blackboard 里能看到 **Ripple Spread** 这一行，后面接线都要用到它。

---

## 二、理解 Ripple Spread 在公式里的位置

扩散的相位公式需要是：

**相位 = (半径 − ElapsedTime × RippleSpread) × 密度**

也就是说：
- **「时间」**不是单独的 ElapsedTime，而是 **ElapsedTime × RippleSpread**；
- 这一项要接到 **Subtract 的 B 口**；
- **Subtract 的 A 口** = 半径（Polar 的 R）。

所以 Ripple Spread 的接法是：**先和 ElapsedTime 相乘，再把结果接到 Subtract 的 B 口**。

---

## 三、具体接线步骤（按节点来）

### 步骤 0：确认你已有的结构

确保图里已经有：
- **Polar Coordinates** → **Split** → **R**（半径）；
- 一个 **Subtract**，用来算「半径 − 时间」；
- **Subtract 的 Out** 后面接 **Multiply（密度）** → **Sine**。

并且：
- **Subtract 的 A 口** = 半径（Polar 的 R）；
- **Subtract 的 B 口** = 目前很可能是 **ElapsedTime** 直接连过来的。

下面是在「已有 Subtract」的基础上，把 **Ripple Spread** 接进去。

---

### 步骤 1：断开「ElapsedTime → Subtract 的 B 口」

1. 找到 **Elapsed Time**（Blackboard 属性）在图里的 **Property 节点**。
2. 看从它 **Out** 连出去的那根线：
   - 如果是直接连到 **Subtract 的 B 口**，就**只断这一根**（点中线，Delete；或从 Subtract 的 B 口把线拖开）。
   - 如果 ElapsedTime 还连到别的地方，**不要动那些线**，只断「到 Subtract 的 B 口」的那一根。
3. 断完后：Subtract 的 B 口暂时空着，我们下一步会接「ElapsedTime × RippleSpread」。

---

### 步骤 2：新建一个 Multiply，用来算「ElapsedTime × RippleSpread」

1. 在空白处 **右键** → **Create Node** → **Math** → **Multiply**。
2. 这个 Multiply 只做一件事：**A × B = ElapsedTime × RippleSpread**。
3. **A 口**：
   - 从 Blackboard 里把 **Elapsed Time** 拖到画布上（会生成一个 Property 节点），或找到图里已有的 **Elapsed Time** 节点；
   - 把 **Elapsed Time** 的 **Out** 接到这个 Multiply 的 **A 口**。
4. **B 口**：
   - 从 Blackboard 里把 **Ripple Spread** 拖到画布上（会生成一个 Property 节点），或找到图里已有的 **Ripple Spread** 节点；
   - 把 **Ripple Spread** 的 **Out** 接到这个 Multiply 的 **B 口**。
5. 这个 Multiply 的 **Out** 就是「ElapsedTime × RippleSpread」，后面简称 **T**。

---

### 步骤 3：把 T 接到 Subtract 的 B 口

1. 找到 **Subtract** 节点（用来算「半径 − 时间」的那个）。
2. 把 **步骤 2** 里 Multiply 的 **Out** 拖到 **Subtract** 的 **B 口**。
3. 确认：
   - **Subtract 的 A 口** = 半径（Polar 的 R 或 Length 的输出）；
   - **Subtract 的 B 口** = 刚才的 **T**（ElapsedTime × RippleSpread）。

这样 Subtract 的输出就是：**半径 − (ElapsedTime × RippleSpread)**，波前会随 ElapsedTime 从中心往外移，且由 Ripple Spread 控制快慢。

---

### 步骤 4：检查整条链（避免接反）

整条数据流应该是：

```
[半径]  来自 Polar 的 R（或 Length）
    ↓
    → Subtract 的 A 口
[时间×速度]  ElapsedTime → Multiply(A)  ← RippleSpread → Multiply(B)
    ↓              Multiply 的 Out
    → Subtract 的 B 口
    ↓
Subtract 的 Out → Multiply(密度) 的 A 口  ←  Float(20) 或 Ripple Density → Multiply 的 B 口
    ↓
Multiply 的 Out → Sine 的 In
```

**最容易错的两点：**
- **Subtract 的 A/B 接反**：若把 T 接到 A、半径接到 B，结果变成 (T − 半径)，波纹不会往外扩。正确是 **A = 半径，B = T**。
- **忘记 Multiply**：Ripple Spread 必须和 ElapsedTime **先乘再**接到 Subtract 的 B，不能把 Ripple Spread 直接接到 B。

---

## 四、一根线一张表（对照检查）

| 序号 | 从哪来（输出） | 接到哪（输入） |
|------|----------------|----------------|
| 1 | **Elapsed Time**（Blackboard）的 **Out** | **Multiply** 的 **A 口**（新建的那颗） |
| 2 | **Ripple Spread**（Blackboard）的 **Out** | **同一颗 Multiply** 的 **B 口** |
| 3 | 这颗 **Multiply** 的 **Out** | **Subtract** 的 **B 口** |
| 4 | **半径**（Polar 的 R 或 Length 的 Out） | **Subtract** 的 **A 口** |
| 5 | **Subtract** 的 **Out** | 后面 **Multiply（密度）** 的 **A 口**（已有） |

---

## 五、效果与脚本控制

- **Ripple Spread = 1**：默认扩散速度。
- **Ripple Spread > 1**（如 1.5、2）：波前移动更快，同一秒内扩散更远。
- **Ripple Spread < 1**（如 0.5）：波前移动更慢，扩散更柔和。

若脚本里用 `SetFloat("_RippleSpread", value)`，需要保证 Shader Graph 里该属性的 **Reference** 为 **`_RippleSpread`**，这样运行时脚本就能控制扩散速度。

---

## 六、小结

1. Blackboard 里加 **Float**，命名为 **Ripple Spread**，Reference 设为 **`_RippleSpread`**。
2. 新建 **Multiply**：**A = ElapsedTime，B = Ripple Spread**。
3. **Multiply 的 Out** 接到 **Subtract 的 B 口**；**Subtract 的 A 口** 接半径。
4. 检查 **A = 半径、B = ElapsedTime × RippleSpread**，保存 Shader Graph 即可。

按上面接好后，Ripple Spread 就正确控制涟漪的扩散速度了。

---

## 七、各参数推荐默认值与范围

下面这些值作为**起步用默认值**和**可调范围**，按需微调即可。

### 脚本（ClickRippleEffect）

| 参数 | 推荐默认值 | 建议范围 | 说明 |
|------|------------|----------|------|
| **Duration** | 1.5 | 0.5 ~ 3 | 一次涟漪总时长（秒）。越小整段越快，越大越慢。 |
| **Ripple Spread** | 0（不覆盖） | 0 ~ 3 | 0 = 用材质里的值；>0 时覆盖材质。1=默认速度，1.5=更快，0.6=更慢。 |
| **Override Ripple Strength** | 0（不覆盖） | 0 ~ 1 | 0 = 用材质；>0 时覆盖扭曲强度，看不清时可试 0.3～0.5。 |

### Shader Graph（Blackboard）

| 参数 | 推荐默认值 | 建议范围 | 说明 |
|------|------------|----------|------|
| **Ripple Spread** | 1 | 0.5 ~ 2 | 扩散速度。1=默认，>1 更快，<1 更慢。 |
| **Ripple Density** | 20 | 8 ~ 35 | 圆圈数量（密度）。越大环越多，越小环越少。 |
| **Ripple Width**（若有） | 1 | 0.3 ~ 2 | 每圈宽度。<1 更宽，>1 更窄。 |
| **Elapsed Time** | 0 | 0 ~ 1 | 由脚本驱动，材质里保持 0 即可。 |
| **Click Position** | (0.5, 0.5) | — | 由脚本驱动，材质里保持默认即可。 |

### ClickRippleSceneColor.shader（材质）

| 参数 | 推荐默认值 | 建议范围 | 说明 |
|------|------------|----------|------|
| **扭曲强度**（_RippleStrength） | 0.08 | 0.02 ~ 0.15 | 扭曲强弱。太大容易穿帮，太小看不清。 |
| **波纹密度**（_RippleScale） | 20 | 10 ~ 30 | 圆圈层数。 |
| **扩散范围**（_RippleSpread） | 1 | 0.5 ~ 2 | 扩散快慢/范围。 |

### 常用组合（直接套用）

- **偏快、明显**：Duration = 1，Ripple Spread = 1.2，密度 = 18，强度 = 0.08。
- **偏慢、柔和**：Duration = 2，Ripple Spread = 0.8，密度 = 15，强度 = 0.05。
- **默认平衡**：Duration = 1.5，Ripple Spread = 1，密度 = 20，强度 = 0.08。
