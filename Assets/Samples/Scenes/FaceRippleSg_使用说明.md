# FaceRippleSg 使用说明

**FaceRippleSg** 基于 **RippleSg**，区别是：**扭曲的是你指定的一张纹理图，而不是场景颜色（Scene Color）**。

---

## 水面照镜子模式（默认显示 + 持续波纹）

若要**模拟人用水面照镜子**：默认就显示、不用点击就有波纹、波纹由时间驱动持续波动。

1. 在挂有 **FaceRippleSg** 材质的物体上添加组件 **FaceRippleMirror**（不要用 ClickRippleEffect）。
2. 材质里把「镜子里的图」赋给 **Main Tex**。
3. 运行后该物体**默认可见**，波纹从中心向外持续扩散，**无需点击**。
4. 在 **FaceRippleMirror** 的 Inspector 里可调：
   - **Loop Duration**：一次波纹循环的时长（秒），越小波动越快。
   - **Ripple Center**：波纹中心 (0~1)，默认 (0.5, 0.5) 即画面中心。
   - **Ripple Spread**：扩散速度。
   - **Ripple Strength**：扭曲强度。

---

## 使用步骤（通用）

1. **指定要扭曲的图片**  
   使用 FaceRippleSg 的材质在 Inspector 里会有一个 **Main Tex** 属性（即 `_MainTex`）。  
   把你的图片（如人脸图、UI 图等）拖到 **Main Tex** 上。

2. **选一种驱动方式**  
   - **水面照镜子**：挂 **FaceRippleMirror**，默认显示、持续波纹（见上）。  
   - **点击才涟漪**：挂 **ClickRippleEffect**，和 RippleSg 一样要点一下才出现涟漪。

3. **渲染方式**  
   - 把使用 FaceRippleSg 材质的物体放在场景里（如 Quad、Sprite）。  
   - 不需要再依赖场景先渲染到 RT；直接对 Main Tex 做 UV 扭曲即可。

## 与 RippleSg 的差异

| 项目       | RippleSg        | FaceRippleSg     |
|------------|-----------------|-------------------|
| 颜色来源   | Scene Color     | **Main Tex** 纹理 |
| 典型用途   | 全屏/相机画面涟漪 | 指定图片上的涟漪 / 水面镜子 |
| Main Tex   | 无              | 有，需指定纹理    |
| 水面镜子   | —               | 用 **FaceRippleMirror**，默认显示、持续波纹 |

用 **ClickRippleEffect** 时点击才涟漪；用 **FaceRippleMirror** 时默认显示、持续波纹，只需在材质上设置好 **Main Tex** 即可。
