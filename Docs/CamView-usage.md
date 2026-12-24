# CamView 使用说明

本文档说明 `CamView` 组件在场景 **Game.unity** 中的用法，便于在其它场景中复用或排查问题。

---

## 1. 组件概述

- **脚本路径**: `Assets/Scripts/Scenes/Games/Components/CamView.cs`
- **命名空间**: `Scenes.Games.Components`
- **作用**: 在 UI 上显示设备摄像头画面。在 `Start` 时创建 `WebCamTexture` 并绑定到指定的 `RawImage`，在 `OnDestroy` 时停止摄像头。

---

## 2. CamView 脚本 API

| 成员 | 类型 | 说明 |
|------|------|------|
| `rawImage` | `RawImage` (SerializeField) | 用于显示摄像头画面的 UI RawImage，**必须在 Inspector 中赋值**。 |

**生命周期行为**:

- **Start**: 若 `rawImage != null`，创建 `WebCamTexture`，赋给 `rawImage.texture` 和 `rawImage.material.mainTexture`，并调用 `webCamTexture.Play()`。
- **OnDestroy**: 若存在 `webCamTexture`，调用 `Stop()` 释放摄像头。

**注意**: 若未在 Inspector 中绑定 `rawImage`，会输出 `"未找到名为CameraView的RawImage"` 的警告，且不会创建/播放摄像头。

---

## 3. 在 Game.unity 中的用法

### 3.1 层级与挂载方式

- **父节点**: `Ui`
- **GameObject 名称**: `CamView`
- **挂载方式**: 在同一个 GameObject 上挂载 **RectTransform + RawImage + CamView**，CamView 的 `rawImage` 引用**本物体上的 RawImage 组件**（自引用）。

即：一个 UI 节点既当“显示用的 RawImage”，又挂 CamView 脚本，脚本里只绑这一个 RawImage。

### 3.2 组件与引用

| 组件 | 说明 |
|------|------|
| RectTransform | UI 矩形，锚点 (1,0)-(1,0)，尺寸约 326.8×224.54，用于定位摄像头小窗。 |
| RawImage | 显示纹理的 UI，初始可带占位贴图，运行时会被替换为摄像头画面。 |
| CamView | 脚本组件，`rawImage` 指向本物体上的 RawImage。 |

### 3.3 在场景中的配置要点

1. **必须绑定 RawImage**  
   在 Inspector 中把**本物体**的 `RawImage` 拖到 CamView 的 `rawImage` 槽位；否则运行时只会打日志，不会显示摄像头。

2. **节点需在 Canvas 下**  
   CamView 在 `Ui` 下，`Ui` 在 Canvas 下，保证是正常 UI 渲染层级。

3. **无需子节点**  
   Game.unity 中的 CamView 没有子节点，仅自身一个 RawImage 即可。

---

## 4. 在其它场景中复用步骤

1. 在 Canvas（或你的 UI 根节点）下新建一个空 GameObject，命名为例如 `CamView`。
2. 为该物体添加 **RectTransform**（若是 UI 下新建，默认会有）。
3. 添加 **RawImage** 组件（可设占位图或留空）。
4. 添加 **CamView** 组件，将**本物体**的 `RawImage` 拖到 CamView 的 `rawImage` 字段。
5. 根据需要调整 RectTransform 的锚点、位置和大小。

运行后，该 RawImage 会显示设备摄像头画面，场景卸载或物体销毁时会自动停止摄像头。

---

## 5. 相关文件

- 脚本: `Assets/Scripts/Scenes/Games/Components/CamView.cs`
- 场景: `Assets/Scenes/Game.unity`（GameObject: `Ui` → `CamView`）
