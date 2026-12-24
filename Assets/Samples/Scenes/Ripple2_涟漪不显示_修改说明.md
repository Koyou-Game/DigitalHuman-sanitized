# Ripple 2 点击无涟漪 — 连线检查与修改说明

脚本传的变量名和 Shader 里一致（`_ClickPosition`、`_ElapsedTime`），且：
- **Polar Coordinates 的 Center** 已接 **ClickPosition** ✓  
- **ElapsedTime** 已接进涟漪那一条线 ✓  

当前问题：**驱动涟漪的那颗 Multiply 的 B 口仍然接的是 Time 节点**。  
`Time` 是游戏运行总时间（几十、几百秒），乘上 ElapsedTime 后：
- 数值过大 → 后面 Sine/Clamp 一直饱和，可能看不到 0→1 扩散的涟漪；
- **即使能看到，第二次、第三次点击时扩散会明显变快**（因为相位 = ElapsedTime × Time，Time 一直在增大，所以同一段 ElapsedTime 对应的相位变化越来越大，看起来就「一圈比一圈快」）。

---

## 必须改的一步：把 Time 换成常数 1

### 1. 打开 Ripple 2 Shader Graph

在 Project 里双击 **Ripple 2**，打开 Shader Graph 编辑窗口。

### 2. 找到那颗 Multiply

- 在图上找到 **Time** 节点（节点名就是 "Time"）。
- 看 **Time** 的 **Out** 连到哪：会连到一颗 **Multiply** 的 **B 口**（或第二个输入）。
- 这颗 **Multiply** 的 **A 口**接的是 **ElapsedTime**（Blackboard 里的属性）。  
  → 就是这一颗，要改它的 B 口。

### 3. 让波纹「一层层向外扩散」——具体怎么接（按节点一步步做）

如果只把 Time 换成 1，相位会变成 **ElapsedTime × 1**，和**半径无关**，环不会从中心往外动。  
要让多层从中心**依次向外扩散**，相位必须是 **(半径 − ElapsedTime) × 密度**。下面按「从哪根线接到哪」写清楚。

---

#### 第一步：找到或做出「半径」

- **如果图里已有 Polar Coordinates**：  
  找到 **Polar Coordinates** 节点，看它的输出里有一个叫 **Radial**（或 **R**）的——那就是「半径」，先记住这个出口。
- **如果没有 Polar、但有 UV 和 Click Position**：  
  1. 新建 **Subtract**：Create Node → Math → **Subtract**。  
  2. **Subtract** 的 **A** 接 **UV**（主 UV），**B** 接 **Click Position**（Blackboard 里的属性）。  
  3. 再新建 **Length**：Create Node → Math → **Length**。  
  4. **Length** 的输入接上一步 **Subtract** 的输出。  
  这样 **Length 的输出**就是「半径」，后面都当它是「半径」用。

---

#### 第二步：做「半径 − 时间」

1. 新建一个 **Subtract**（若已有可复用）。  
2. **A 口**：接 **第一步的「半径」**（Polar 的 Radial，或 Length 的输出）。  
3. **B 口**：接 **ElapsedTime**（Blackboard 里的 **Elapsed Time** 属性）。  
4. 这个 Subtract 的 **Out** 就是「(半径 − 时间)」。

---

#### 第三步：乘上密度得到「相位」

1. 新建一个 **Multiply**（或用原来接 Time 的那颗，把它的输入改掉）。  
2. **A 口**：接 **第二步 Subtract 的 Out**（半径 − 时间）。  
3. **B 口**：新建 **Float**（Create Node → Input → Basic → **Float**），把数值设为 **20**（可调，越大环越密）。  
4. 这个 Multiply 的 **Out** 就是「相位」。

---

#### 第四步：相位进 Sine，后面照旧

1. 找到原来接 **Sine** 的那根线（一般是某颗 Multiply 或 Time 接到 Sine 的 **In**）。  
2. **断开**原来接在 Sine **In** 上的线。  
3. 把 **第三步 Multiply 的 Out** 拖到 **Sine** 的 **In**。  
4. 原来 Sine 后面的 **Clamp**、**Scene Color 偏移** 等都不用动。

---

#### 小结（一根线一根线对照）

| 从哪来 | 接到哪 |
|--------|--------|
| 半径（Polar 的 Radial **或** Length 的输出） | Subtract 的 **A** |
| **Elapsed Time**（Blackboard） | Subtract 的 **B** |
| Subtract 的 **Out** | Multiply 的 **A** |
| Float(20) 的 **Out** | Multiply 的 **B** |
| Multiply 的 **Out** | **Sine** 的 **In** |

这样接好后，ElapsedTime 从 0 到 1 时，波前会从中心走到边缘，多层环会**动态依次向外扩散**。

### 4. 若你之前只改了 Time → 1（没有用半径）

1. **断开**：Time → 那颗 Multiply 的 B 口 的线。  
2. **接 Float(1)**：新建 Float 设为 1，接到该 Multiply 的 B 口（只解决「第二次变快」）。  
3. 再按上面 **第一步～第四步** 做一条新线：**(半径 − ElapsedTime) × 20 → Sine**，并把 Sine 的输入改接这条新线，才能看到一层层往外扩。

### 5. 保存

Ctrl+S 保存 Shader Graph，回到 Unity 运行场景再点击 Quad 测试。

---

## 改完后你会看到什么

- **Ripple 2** 主要做的是「水纹**扭曲**」：用 Scene Color 当背景，在点击处让画面**随涟漪强度扭曲**，不会画一条明显的白圈。
- 改对后：点击时，**点击那一块背景会有一圈「波动扭曲」**，大约 1.5 秒内从中心往外扩散，然后慢慢停。  
  若扭曲很不明显，把前面说过的「扭曲强度」从 0.02 调到 0.08～0.1 再试。

---

## 若你还要「可见的一圈白边/涟漪线」

Ripple 2 当前只把涟漪强度用来做 **Scene Color 的采样偏移**（扭曲），没有把涟漪强度画成颜色/透明度。  
若你希望除了扭曲外，还有**一圈可见的亮边或半透明环**从点击处扩散，需要在图里把 **Clamp 的 Out**（涟漪强度 0～1）接到最终 **Base Color** 或 **Alpha**（例如和 Scene Color 做混合），这要额外加节点。上面先完成「Time → 1」这一步，先看到扭曲再考虑加可见环。

---

## 脚本与变量小结

| 项目           | 状态 |
|----------------|------|
| 脚本 SetVector("_ClickPosition", uv) | ✓ 正确 |
| 脚本 SetFloat("_ElapsedTime", t)     | ✓ 正确 |
| Shader 里 ClickPosition → Polar Center | ✓ 已接 |
| Shader 里 ElapsedTime 接进涟漪路径   | ✓ 已接 |
| **必须改**     | **Multiply 的 B 口：Time 断开，接 Float(1)** |
