# Game.unity 场景流程说明

本文档整理 **Assets/Scenes/Game.unity** 的进入方式、场景层级与脚本流程，便于维护和与其它场景（如 PortraitV3 引导流程）区分。

---

## 1. 场景在应用中的位置

### 1.1 谁进入 Game 场景

- **入口**: 当前逻辑下，只有 **Splash** 会跳转到 Game。
- **代码位置**: `Assets/Scripts/Scenes/Splashes/SplashView.cs`
  - `LoadData` 中在短暂延迟后执行:  
    `AppStateMachine.Instance.EnqueueState(new GameState());`
- **状态与加载**: `Assets/Scripts/Scenes/Games/GameState.cs`
  - `Enter()` 中: `await SceneManager.LoadSceneAsync("Game").ToUniTask();`
  - 加载完成后查找场景中的 `GameScene`，挂上 `GameAgent` 并调用 `GameScene.Enter()`。

**结论**: 流程为 **Splash → GameState → 加载 Game 场景 → GameScene.Enter()**。

### 1.2 与 Build Settings 的关系

- **EditorBuildSettings**（`ProjectSettings/EditorBuildSettings.asset`）中当前 **不包含** Game.unity。
- 构建顺序为: Splash → GuideHi → GuideFace → GuideQuestions → GuideLoading → Chatting → Result。
- 因此 Game 场景通常用于:
  - 在编辑器中直接打开 Game.unity 运行（`GameScene.Start` 里在 `#if UNITY_EDITOR` 下会创建 `GameAgent` 并跑场景流程），或  
  - 通过 Splash 进入（若把 Game 加入 Build Settings 且实际从 Splash 启动）。

---

## 2. 场景层级概览（根节点）

Game.unity 根层级下主要对象（m_Father: 0）如下:

| 根节点 | 说明 |
|--------|------|
| **LivePortraitManagers** | 直播/人像相关管理，其下挂有 **WebsocketManager**、Footer 等 |
| **EventSystem** | Unity UI 事件系统 |
| **Game** | 场景逻辑根，挂载 **GameScene** + **GameManager**，关联 UI/Driving/Chat 等 |
| **Driving** | 挂载 **DrivingView**，驱动口型/语音播放等 |
| **Cameraman** | 相机根节点，含 Main Camera 等 |
| **Ui** | 主 Canvas（含 GameUiView 使用的 Footer、GeneratePanel、ChatIf 等 UI） |
| **Scene** | 场景 3D/环境节点 |
| **Chat** | 挂载 **ChatView**，聊天与语音识别入口 |

---

## 3. 脚本流程（状态 → 场景 → 管理器 → 子视图）

### 3.1 状态与场景

```
GameState.Enter()
  → SceneManager.LoadSceneAsync("Game")
  → 查找 GameScene，设置 ViewModel = new GameAgent()
  → GameScene.Enter()
```

- **GameScene**（`Assets/Scripts/Scenes/Games/GameScene.cs`）
  - 持有 `GameManager gameView`。
  - `Enter()`: `await gameView.LoadData(ViewModel);`
  - `Exit()`: `await gameView.UnloadData();`

### 3.2 GameManager 的加载/卸载顺序

**GameManager**（`Assets/Scripts/Scenes/Games/GameManager.cs`）是场景中的“总视图”，负责把 **GameAgent** 数据灌到各子视图并订阅肖像纹理:

- **LoadData(data)** 顺序:
  1. 把 workflow 相关文件名写入 `data`（generate / genderDetector / emotionDetect）。
  2. `await uiView.LoadData(data);`  （GameUiView）
  3. `await drivingView.LoadData(data);`  （DrivingView）
  4. `await chatView.LoadData(data);`  （ChatView）
  5. 订阅 `Data.ImageTexture`，将当前纹理赋给 `portraitLm`（LiveMesh）。

- **UnloadData()** 顺序（与加载相反）:
  1. 取消 ImageTexture 订阅。
  2. `chatView.UnloadData()` → `drivingView.UnloadData()` → `uiView.UnloadData()`。

### 3.3 子视图与 GameAgent 的职责

| 组件 | 脚本 | 主要职责 |
|------|------|----------|
| **GameManager** | `GameManager.cs` | 协调 uiView / drivingView / chatView，维护 backgroundLm、portraitLm，注入 workflow 文件名与 ImageTexture |
| **GameUiView** | `GameUiView.cs` | 生成按钮、Pad、聊天输入、发送/语音按钮、ComfyUI 信号等 UI 逻辑；加载/保存生成文案与上次生成图 |
| **DrivingView** | `DrivingView.cs` | 订阅 `Data.PlayTrigger`，驱动 `voiceAs`（AudioSource）做语音/口型播放 |
| **ChatView** | `ChatView.cs` | 聊天配置、ChatSample、语音识别（STT）；订阅 `Data.RecordTrigger`，识别结果通过 `DealingTextCallback` 发给聊天 |

**GameAgent**（ViewModel）提供:
- workflow 文件名属性（Generate / GenderDetector / EmotionDetect）。
- `ImageTexture`（Reactive）、`PlayTrigger`、`RecordTrigger` 等，供上述视图与驱动使用。

---

## 4. 流程简图

```
Splash (SplashView.LoadData)
    ↓
AppStateMachine.EnqueueState(GameState)
    ↓
GameState.Enter()
    ↓
SceneManager.LoadSceneAsync("Game")
    ↓
GameScene.Enter()  →  GameManager.LoadData(GameAgent)
    ↓
    ├─ uiView.LoadData      (UI、生成、Pad、聊天入口、ComfyUI 监听)
    ├─ drivingView.LoadData (播放/口型驱动)
    ├─ chatView.LoadData    (聊天、STT、RecordTrigger)
    └─ portraitLm 订阅 ImageTexture
```

退出时: **GameState.Exit()** → **GameScene.Exit()** → **GameManager.UnloadData()**（先 Chat/Driving/UI，再取消纹理订阅）。

---

## 5. 相关文件索引

| 类型 | 路径 |
|------|------|
| 场景 | `Assets/Scenes/Game.unity` |
| 状态 | `Assets/Scripts/Scenes/Games/GameState.cs` |
| 场景入口 | `Assets/Scripts/Scenes/Games/GameScene.cs` |
| 总视图 | `Assets/Scripts/Scenes/Games/GameManager.cs` |
| ViewModel | `Assets/Scripts/Scenes/Games/GameAgent.cs` |
| UI 视图 | `Assets/Scripts/Scenes/Games/Components/GameUiView.cs` |
| 驱动视图 | `Assets/Scripts/Scenes/Games/Components/DrivingView.cs` |
| 聊天视图 | `Assets/Scripts/Scenes/Games/Components/ChatView.cs` |
| 进入 Game 的调用处 | `Assets/Scripts/Scenes/Splashes/SplashView.cs` |
| 构建顺序 | `ProjectSettings/EditorBuildSettings.asset` |

---

以上为 Game.unity 的场景流程整理，可与 **Docs/CamView-usage.md**（Game 场景中 CamView 的用法）配合使用。
