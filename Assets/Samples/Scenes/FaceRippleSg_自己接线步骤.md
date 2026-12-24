# FaceRippleSg 自己接线步骤

目标：把「用 Scene Color」改成「用你指定的一张图（Main Tex）」做涟漪扭曲，其余逻辑不变。

---

## 第一步：准备「主纹理」属性

1. 打开 **FaceRippleSg**。
2. 在左侧 **Blackboard** 里看有没有 **Main Tex**（或任意一个 **Texture 2D** 属性）。
3. 若没有：点 Blackboard 左上角 **「+」** → 选 **Texture 2D** → 名称改成 **Main Tex**，Reference 用 **`_MainTex`**（方便脚本里 SetTexture）。

---

## 第二步：去掉 Scene Color，改用 Sample Texture 2D

1. 找到图上 **Scene Color** 节点（原来接在 **Base Color** 上的那个）。
2. **删掉** Scene Color 节点（选中 → Delete）。
3. 右键空白处 → **Create Node** → 搜索 **Sample Texture 2D** → 添加 **Sample Texture 2D**。

---

## 第三步：接「纹理」和「UV」

1. **接纹理**  
   - 从 Blackboard 把 **Main Tex** 拖到画布上（会出一个 Property 节点）。  
   - 把 **Main Tex** 的 **Out** 接到 **Sample Texture 2D** 的 **Texture** 口。

2. **接 UV**  
   - 找到**原来接到 Scene Color 的 UV 的那根线**（一般是「某个 Add 的输出」= 基础 UV + 涟漪偏移）。  
   - 把那根线改接到 **Sample Texture 2D** 的 **UV** 口（不要接到 Scene Color 了，因为已经删掉）。

---

## 第四步：接输出到 Base Color

- 把 **Sample Texture 2D** 的 **RGBA** 输出接到 **Surface** 的 **Base Color**。  
- 若 Base Color 只接受 RGB，可接 **Sample Texture 2D** 的 **R、G、B** 三个口，或用 **Split** 把 RGBA 拆开再只接 RGB。

---

## 小结（谁接谁）

| 从哪来 | 接到哪 |
|--------|--------|
| **Main Tex**（Blackboard 拖出来的 Property）**Out** | **Sample Texture 2D** 的 **Texture** |
| **原来接 Scene Color 的 UV**（Add 的输出 = UV + 涟漪 offset） | **Sample Texture 2D** 的 **UV** |
| **Sample Texture 2D** 的 **RGBA**（或 R、G、B） | **Surface** 的 **Base Color** |

接好后，在材质里把你要扭曲的图赋给 **Main Tex** 即可。
