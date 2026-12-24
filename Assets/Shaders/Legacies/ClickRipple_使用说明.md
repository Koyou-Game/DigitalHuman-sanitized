# 点击水波纹（Scene Color）使用说明

## 资源

- **Shader**：`Assets/Shaders/ClickRippleSceneColor.shader`（Custom/ClickRippleSceneColor）
- **脚本**：`Assets/Scripts/ClickRippleEffect.cs`

## 步骤

### 1. 材质

- 新建材质，Shader 选 **Custom/ClickRippleSceneColor**。
- **Surface Type** 保持 **Transparent**（默认即可）。
- 扭曲强度、波纹密度可在材质里调。

### 2. 背景 Quad

- 在场景里放一个 **Quad**，铺满相机视野（或你要的背景范围）。
- 把上面材质赋给 Quad 的 **Mesh Renderer**。
- 给 Quad 加上 **Collider**（如 Box Collider），用于点击检测。

### 3. 脚本

- 在**有 Collider 的物体**上挂 **ClickRippleEffect**。
- **Ripple Layer**：拖入**使用 ClickRippleSceneColor 材质的物体**的 Renderer（显示涟漪的那一层）。
- **Click Target**（可选）：拖入**被点击的 Quad/背景**的 Transform。只有点击到它时才触发，并把涟漪显示在 Ripple Layer 上。若不填，则只有点击到 Ripple Layer 本身才触发。
- 若「涟漪层」和「背景 Quad」是同一个物体，Ripple Layer 填它，Click Target 留空即可。

### 4. URP 设置

- **Edit → Project Settings → Graphics** 里用的 URP Asset，需开启 **Opaque Texture**（你当前已开启）。
- Quad 要在**场景中其他物体之后**渲染（例如放在最前或调高 Sort Order），这样才能正确采样到背后的 Scene Color。

### 5. 运行

- 运行场景，用鼠标点击背景 Quad，点击处会出现一圈向外扩散的水波纹扭曲。

## 参数

| 位置 | 参数 | 说明 |
|------|------|------|
| 材质 | 扭曲强度 | 越大扭曲越明显，约 0.02～0.05 |
| 材质 | 波纹密度 | 波数，越大环越密 |
| 脚本 | Duration | 一次涟漪持续时间（秒） |
| 脚本 | Debug Log | 勾选后会在 Console 打印触发信息 |
