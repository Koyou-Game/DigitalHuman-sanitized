# Scene Color 水纹扭曲 — 三步排查

按下面顺序逐项检查，确保「URP 提供画面」「物体顺序」「材质透明」都正确。

---

## 一、URP 是否提供「当前画好的画面」（Opaque Texture）

Scene Color 节点需要读到「已经画完的不透明画面」，URP 里对应的是 **Opaque Texture**。

### 怎么查

1. 在 Project 里找到 **URP 资源**  
   - 常见名字：`UniversalRenderPipelineAsset`、`URP-High`、`Pipeline Asset` 等，或在 **Edit → Project Settings → Graphics** 里看 **Scriptable Render Pipeline Settings** 指向哪个资源。
2. 选中该 URP Asset，在 **Inspector** 里往下找：
   - **Rendering** 或 **Advanced** 区域；
   - 是否有 **Opaque Texture** / **Copy Depth** / **Opaque Downsampling** 等选项。
3. 把 **Opaque Texture** 设为 **On** 或 **Force Prepass**（不同 Unity/URP 版本文案可能略有差异，选「开启不透明纹理」那一项即可）。

### 找不到或没有这个选项时

- 确认项目用的是 **URP**（不是 Built-in）。
- Unity 版本过旧时，可能叫 **Depth Priming** 或没有该选项，可查当前版本文档：  
  [URP Opaque Texture](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest) 中 “Opaque Texture” / “_CameraOpaqueTexture” 的说明。

### 怎么确认生效

- 打开 Ripple 2 材质，若 **Base Color 来自 Scene Color**，开启 Opaque Texture 后，运行时应能看到「背景画面」而不是黑/粉。若之前是黑或错屏，打开后变正常，就说明这一步对了。

---

## 二、背景物体是否在「相机和场景之间」

使用 Scene Color 的物体要**盖在已经画好的场景前面**，这样它采样到的才是背后的内容，再用水纹去扭曲。

### 怎么查

1. **层级关系（谁先画）**  
   - 在 **Scene** 或 **Hierarchy** 里看：  
     - 相机先画「场景里的不透明物体」；  
     - 再画你这个「带 Ripple 2 + Scene Color 的背景物体」。  
   - 若背景物体在场景最远处或被别的物体挡住，就看不到它扭曲背后的东西。
2. **常用做法**  
   - 背景物体放在相机**前面一点**（例如 Quad 在相机前 1～5 米），且**盖住视野**（全屏或主要区域），这样它相当于「贴在镜头前的一层膜」，采样并扭曲后面的 Scene Color。
3. **Sorting / 渲染顺序**  
   - 若用了 **Sorting Layer** 或 **Order in Layer**，确保这一层在「场景」之后画（数字更大或 Layer 更靠后），且不要被其他透明物体完全挡住。

### 简单自检

- 运行时暂时把 Ripple 2 的 **Base Color** 改成纯色（不接 Scene Color），若能看到这块颜色，说明物体在视野内、会被画出来；再接回 Scene Color，就能判断是「没画到」还是「Scene Color 没内容」。

---

## 三、材质是否设为透明（Surface Type = Transparent）

若材质是 **Opaque**，会完全盖住背后的 Scene Color 采样结果，看起来就没有「透过背景再扭曲」的效果。

### 怎么查

1. 选中 **使用 Ripple 2 的材质**（不是 Shader Graph 资源，是材质球）。
2. 在 Inspector 里看 **Surface Options**（或 Shader 最上方）：
   - **Surface Type** 选 **Transparent**；
   - **Blending** 选 **Alpha**（或你需要的混合模式）。
3. 若 Shader Graph 里没开放 Surface Type，则在 **Ripple 2 的 Graph** 里：
   - 在 **Graph Inspector**（选主节点时右侧）把 **Surface** 改成 **Transparent**，保存，再让材质用这个 Shader。

### 怎么确认

- 设为 Transparent 后，运行时应能**同时看到背后的场景 + 水纹扭曲**；若仍是完全不透明的一块色，多半仍是 Opaque 或混合模式不对。

---

## 小结（对应你问的三点）

| 问题 | 在哪查 | 要改成什么 |
|------|--------|------------|
| URP 是否提供画面 | Project 里 URP Asset → Inspector | **Opaque Texture = On**（或同含义选项） |
| 背景物体顺序 | Scene/Hierarchy、相机与物体位置 | 物体在**相机和场景之间**、能盖住视野且先于/同于其它透明物体绘制 |
| 材质透明 | 材质 Inspector 或 Ripple 2 Graph 主设置 | **Surface Type = Transparent**，Blending = Alpha |

按上面三步都改对后，再配合之前的「扭曲强度 0.02 → 0.1」和点击脚本，水纹扭曲效果就会正常出现。

---

## 四、补充：看不到 Quad 的纯色（被 Ripple 挡住）

现象：Quad（背景）物体在 Ripple **后面**，把材质改成纯色也**看不到**这块颜色。

原因：谁离相机更近、谁后画，谁就会盖住后面的。Quad 在 Ripple 后面时，通常是 **Ripple 先画（或离相机更近）**，把 Quad 完全挡住了，所以看不到 Quad 的任何颜色（纯色或 Scene Color 都一样）。

目标：要让「带 Scene Color 水纹的 Quad」出现在画面上，需要 **Quad 在视觉上最靠前**——即 Quad 要么离相机更近，要么渲染顺序在 Ripple 之后。

### 做法 A：改物体前后关系（推荐）

1. 在 Scene 里看 **Quad** 和 **Ripple** 的 **Transform → Position → Z**（假设相机朝 -Z 看）。
2. 让 **Quad 的 Z 比 Ripple 大**（更靠近相机），例如：
   - 相机在 0，Ripple 在 -5，则把 **Quad 放在 -3**（在相机和 Ripple 之间）。
3. 这样从相机看过去：先看到 Quad（带水纹的 Scene Color），后面才是 Ripple/场景。

若你的 Ripple 是「全屏一层」、Quad 是「背景」，通常应做成：
- **背景 = 离相机远**（或先画），
- **Quad（用 Ripple 2 + Scene Color）= 离相机近**（或后画），这样水纹层才盖在背景前面。

### 做法 B：改渲染顺序（不动机体位置）

1. 选中 **Quad 用的材质**（Ripple 2 材质）。
2. 在 Inspector 里找到 **Render Queue**（有时在 Shader 最下方，或需在 Shader Graph 里设）。
3. 把 Quad 材质的 **Render Queue** 设成比 Ripple 材质**更大**，例如：
   - Ripple 材质 3000 → Quad 材质 **3010** 或 **3050**。
4. 数值大的后画，后画的会盖在前面画的上方（在透明混合下），所以 Quad 会显示出来。

### 做法 C：确认只有一层在做水纹

若你希望「背景 = Quad，上面再加水纹」，通常只需**一个**物体用 Ripple 2 + Scene Color：
- 这个物体就是**离相机最近的一层**（或 Render Queue 最大），
- 其它（真正背景图、场景）在它后面。

若同时有「Ripple 物体」和「Quad 物体」两个，且都可见，容易搞混谁前谁后；可以暂时**关掉 Ripple 的 MeshRenderer**，只留 Quad 用 Ripple 2 材质，看是否能先看到 Quad 的纯色，再接回 Scene Color。

### 小结

| 现象 | 原因 | 改法 |
|------|------|------|
| Quad 在 Ripple 后面，看不到 Quad 颜色 | Ripple 挡住了 Quad | Quad 移近相机，或 Quad 材质 Render Queue 设得比 Ripple 大 |
| 想先看到 Quad 再调 Scene Color | 同上 | 同上，确保 Quad 能先被看到（纯色可见），再接 Scene Color |
