# RippleSg 遮罩/羽化问题排查与修复

你遇到的现象：
- 输入 **MakeFeather** 后看不到涟漪
- 裁剪没效果，涟漪消失在方框里
- 没有径向衰减效果

根据当前 RippleSg 的连线，主要有下面几个问题和改法。

---

## 问题 1：Smoothstep 方向反了（遮罩反了）

**现象**：一加遮罩/羽化，整块涟漪就没了。

**原因**：  
`smoothstep(Edge1, Edge2, r/MaskRadius)` 的含义是：
- 当 **In（r/MaskRadius）≤ Edge1** → 输出 **0**
- 当 **In ≥ Edge2** → 输出 **1**
- 中间平滑过渡

也就是说：**半径小（中心）→ 0，半径大（边缘）→ 1**。  
而我们要的圆形遮罩是：**中心可见（1），边缘外不可见（0）**，所以当前相当于「中心被裁掉、外面留着」，涟漪就没了。

**改法**：在 **Smoothstep 和后面接 Alpha 的 Multiply 之间**加一个 **One Minus**：

1. 找到 **Smoothstep** 的 **Out** 连到 **Multiply**（再连到 Surface Description.Alpha）的那根线。
2. **断开**这根线。
3. 新建 **One Minus**（Create Node → Math → **One Minus**）。
4. **Smoothstep 的 Out** → **One Minus 的 In**。
5. **One Minus 的 Out** → 接到刚才那个 **Multiply** 的 **A 口**（原来接 Smoothstep 的那里）。

这样：**遮罩 = 1 - smoothstep(...)**，中心=1、边缘外=0，圆形遮罩方向就对了。

---

## 问题 2：Smoothstep 的 Edge2 必须是 1

**现象**：调 MakeFeather 或遮罩时行为异常或全透明。

**原因**：  
圆形遮罩的羽化区间应该是「从 (MaskRadius - MakeFeather)/MaskRadius 到 1」：  
- **Edge1** = (MaskRadius - MakeFeather) / MaskRadius（你图里用 Divide 算出来的那个）  
- **Edge2** = **1**（归一化半径的最大处）

如果 **Edge2** 接的是 **0** 或别的数，smoothstep 会错乱，容易整块变 0 或反直觉。

**改法**：  
接在 **Smoothstep 的 Edge2** 上的那个 **Float** 节点，数值设为 **1**（在 Inspector 或节点上把值改成 1）。

---

## 问题 3：MakeFeather 不能 ≥ MaskRadius（MakRadius）

**原因**：  
Edge1 = (MaskRadius - MakeFeather) / MaskRadius。  
若 **MakeFeather ≥ MaskRadius**，分子 ≤ 0，Edge1 ≤ 0，羽化区间会错，甚至整块透明。

**改法**：  
- 保证 **MakeFeather < MaskRadius**（例如 MaskRadius=0.8，MakeFeather=0.05～0.2）。  
- 你图里属性名是 **MakRadius**（少了个 s），Inspector 里调的是「遮罩半径」那个即可。

---

## 问题 4：径向衰减要接对地方

**现象**：没有「中间强、边缘弱」的效果。

**原因**：  
径向衰减要同时影响两处：  
1. **波纹强度**（驱动扭曲的那路）：强度 × 径向衰减  
2. **最终 Alpha**（遮罩）：遮罩 Alpha × 径向衰减（可选，让边缘更自然）

**改法**：  
- 找到「径向衰减」那条链：**One Minus**（1 - r/MaskRadius）→ **Saturate** → **Power(RdialFade)**，得到 **径向衰减因子**。  
- **强度**：在算完波纹强度之后，再乘上这个 **径向衰减因子**（用 Multiply：A=强度，B=径向衰减因子）。  
- **Alpha**：若希望边缘也随半径弱化，把 **径向衰减因子** 再乘到「遮罩 Alpha」上（即 Smoothstep → One Minus → 再乘径向衰减 → 再接到 Alpha 的 Multiply）。

注意：你图里属性名是 **RdialFade**（少了个 a），就是径向衰减系数。

---

## 问题 5：属性名拼写（可选）

当前 Shader Graph 里：  
- **MakeFeather** → 应为 Mask Feather（边缘羽化）  
- **MakRadius** → 应为 Mask Radius（遮罩半径）  
- **RdialFade** → 应为 Radial Fade（径向衰减）

不改也能用，但若以后用脚本 `SetFloat`，要用实际 Reference（如 `_MakeFeather`、`_MakRadius`、`_RdialFade`）。

---

## 推荐检查顺序

1. **先加 One Minus**（Smoothstep → One Minus → Multiply → Alpha），看涟漪是否重新出现、是否变成圆形裁切。  
2. **确认 Edge2 = 1**。  
3. **确认 MakeFeather < MakRadius**（例如 0.1 和 0.8）。  
4. **确认径向衰减**：径向衰减因子的 Out 接到「强度」的 Multiply，并可选接到遮罩 Alpha。

按上面改完后，再调 MakeFeather、MakRadius、RdialFade 应能正常出现圆形遮罩、边缘羽化和中间强边缘弱的效果。
