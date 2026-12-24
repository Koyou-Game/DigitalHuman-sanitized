# FaceRippleSg：贴图按比例显示在物体上（不拉伸）

目标：放进 Main Tex 的图片按**比例**完整显示在挂载物体上，不拉伸、不裁切（留黑边也可以接受）。

---

## 一、Shader Graph 里接上 Tiling And Offset

材质已开启 Main Tex 的 **Use Tiling And Offset**，会生成 `_MainTex_ST`。要让贴图使用材质上的 Tiling/Offset（用于按比例显示），需要手动加一个 **Tiling And Offset** 节点：

1. 在 **FaceRippleSg** 里找到 **Sample Texture 2D**（采样 Main Tex 的节点）。
2. 找到**接到 Sample Texture 2D 的 UV 口**的那根线（当前是「Add = 基础 UV + 涟漪偏移」的输出）。
3. **断开**这根线：不要直接连到 Sample Texture 2D 的 UV。
4. 添加节点：**Create Node → Tiling And Offset**。
5. 接线：
   - **UV**：接刚才断开的那根线（即 Add 的输出）。
   - **Tiling**：从 Blackboard 的 **Main Tex** 拖到场景，若该属性开启了 Use Tiling And Offset，会多出 **Tiling** 和 **Offset** 输出，把 **Tiling** 接到本节点的 Tiling。
   - **Offset**：把 Main Tex 的 **Offset** 接到本节点的 Offset。
   - **Out**：接到 **Sample Texture 2D** 的 **UV**。

这样材质上的 **Tiling**（Scale）和 **Offset** 就会作用到采样用的 UV 上。

---

## 二、用脚本按比例设置 Tiling / Offset

挂上 **FaceRippleMirror** 后，勾选 **Aspect Fit**（或使用 **FaceRippleTextureFit** 组件），脚本会根据 Main Tex 的宽高比自动设置材质的 **mainTextureScale** 和 **mainTextureOffset**，使贴图**按比例完整显示**（可能上下或左右留黑边）。

- **宽图**（宽 > 高）：上下留空，整张图可见。
- **高图**（高 > 宽）：左右留空，整张图可见。

无需再在 Inspector 里手动调 Tiling/Offset。

---

## 三、不接 Tiling And Offset 时

若暂时不接 Tiling And Offset 节点，材质上的 Tiling/Offset 不会影响采样，按比例显示会无效，只能靠改 UV 或其它方式实现。
