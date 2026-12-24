# Ripple 2 点击仍无涟漪 — 公式修正说明

改完「Time → Float(1)」后若仍看不到扩散的涟漪扭曲，多半是**波浪公式**没有形成「随时间的扩散环」。

---

## 当前公式在做什么

现在进 **Sine** 的是：

- **Add** 的输出 = **(1 - ElapsedTime) + (Polar 的半径 × RippleCycle)**

也就是：`(1 - t) + radius × RippleCycle`。  
随着 t 从 0→1，`(1-t)` 从 1→0，整体是「整体变小 + 半径带来的偏移」，**不是**「半径方向上一圈随时间往外移」的环，所以要么看不出环，要么环不明显/位置怪。

---

## 正确的扩散环公式（建议改成这样）

要让「一圈」随点击从中心**往外扩散**，Sine 的输入应该和「到中心的距离」与「时间」的差有关，例如：

- **Sine 的输入** = **(半径 − ElapsedTime × 速度) × 波数**

这样当 `半径 ≈ ElapsedTime × 速度` 时，Sine 的相位在 0 附近，就会形成一圈随时间外移的环。

---

## 在 Ripple 2 里怎么改（用 Subtract 代替 Add）

### 1. 找到 Polar 后的 Split

- **Polar Coordinates** 的 **Out** 已接 **Split**。
- Split 的 **R**（第一个分量）一般是**半径**（到点击中心的距离）。

### 2. 断开原来的 One Minus 和 Add

- 断开 **One Minus** 到 **Add** 的线（Add 的 A 口）。
- 断开 **Multiply(半径×RippleCycle)** 到 **Add** 的线（Add 的 B 口）。
- 暂时不用删节点，先让 **Add** 和 **Sine** 之间空出来。

### 3. 新建 Subtract

- 右键 → **Create Node** → **Math** → **Subtract**。
- **Subtract 的 A**：接 **Split 的 R**（半径）。
- **Subtract 的 B**：接 **ElapsedTime**（Blackboard 里的属性）。

这样 **Subtract 输出** = `半径 - ElapsedTime`。

### 4. 用常数放大再进 Sine

- 再建一个 **Multiply**：
  - **A**：接 **Subtract 的 Out**。
  - **B**：**Float** 常数，建议先试 **15～25**（波数，越大环越密）。
- 把这个 **Multiply 的 Out** 接到 **Sine 的 In**（原来接 Add 的那一脚）。

即：**Sine 输入** = **(半径 − ElapsedTime) × 15**（或 20），就会得到随时间往外扩散的一圈。

### 5. 后面不变

- **Sine → Clamp(0,1) → 扭曲那一条（Multiply → … → Scene Color UV）** 保持原样。
- 保存 Shader Graph（Ctrl+S），回 Unity 运行，点击背景看是否出现扩散的涟漪扭曲。

---

## 若仍看不到

1. **确认材质**  
   - 使用 Ripple 2 的材质，**Surface Type = Transparent**，这样才能看到 Scene Color 的扭曲。

2. **确认脚本**  
   - `BackgroundRippleController` 挂在有 Collider 的物体上，**Background Renderer** 指向带 Ripple 2 材质的 Quad（或该 Quad 本身）。
   - 勾选 **Debug Log**，点击后应看到 `[Ripple] 已触发 @ UV=(x,y)` 和 `ElapsedTime` 在变。

3. **加强扭曲强度试一下**  
   - 在脚本里把 **Override Ripple Strength** 设为 **0.2～0.5**，看是否出现扭曲；  
   - 或在材质/Shader 里把 **RippleStrenge**（_RippleStrenge）调大一些。

4. **URP**  
   - 使用 **Opaque Texture**（或当前版本里 Scene Color 所需选项），确保 Scene Color 可用。

按上面改完公式并检查这几点后，应能看到点击处有一圈随时间扩散的水纹扭曲。
