# Chat 使用说明（Game 场景）

本文档整理 **Assets/Scenes/Game.unity** 中 **Chat** 相关组件的用法、数据流与依赖，便于维护和与 PortraitV3 的 Chatting 场景区分。

---

## 1. 概述

### 1.1 本场景中的 Chat 与 PortraitV3 的 Chatting 区别

| 概念 | 所在场景 | 说明 |
|------|----------|------|
| **Chat** | Game.unity | 挂载在根节点 **Chat** 上，由 **ChatView** 封装，使用 **ChatSample** + **ChatSetting** 做对话/语音识别，与 GameAgent、PadAesPanel 等联动。 |
| **Chatting** | Chatting.unity | PortraitV3 流程中的独立场景，使用 **ChattingScene** / **ChattingView** / **ChattingViewModel**，从 GuideLoading 等进入。 |

本文档只描述 **Game 场景中的 Chat**。

### 1.2 Game 场景中 Chat 的职责

- **ChatView**：对接 GameAgent（订阅 `RecordTrigger`），把录音交给 STT，识别结果自动发给 **ChatSample** 发送；对外提供 **UpdatePrompt(emotion)** 供 PadAesPanel 更新 LLM 情绪设定。
- **ChatSample**（Koyou 依赖）：聊天 UI（输入框、发送、历史气泡）、调用 **ChatSetting** 的 LLM 发消息、TTS 播放回复。
- **ChatSetting**：配置 **LLM**（m_ChatModel）、**TTS**（m_TextToSpeech）、**STT**（m_SpeechToText），被 ChatView 和 ChatSample 共用。

---

## 2. 场景层级与引用

### 2.1 Game.unity 中的 Chat 相关节点

| 节点名 | 说明 |
|--------|------|
| **Chat** | 根节点，挂载 **ChatView**，其下通常有 **Canvas-Chat**、**ChatPanel** 等 UI。 |
| **ChatPanel** | ChatSample 使用的聊天面板（m_ChatPanel）。 |
| **ChatIf** / **ChatInfo** | 与聊天入口、Pad 确认后展示的聊天信息区相关的 UI（见 GameUiView / PadAesPanel）。 |

### 2.2 谁引用 ChatView

| 组件 | 文件 | 用法 |
|------|------|------|
| **GameManager** | `GameManager.cs` | `[SerializeField] ChatView chatView`；在 `LoadData` 中 `await chatView.LoadData(data)`，在 `UnloadData` 中 `await chatView.UnloadData()`。 |
| **PadAesPanel** | `PadAesPanel.cs` | `[SerializeField] ChatView chatView`；确认 PAD 或加载存档后调用 `chatView.UpdatePrompt(emotion: emotionText.text)` 同步当前情绪到 LLM 提示词。 |

---

## 3. ChatView 脚本说明

- **脚本路径**: `Assets/Scripts/Scenes/Games/Components/ChatView.cs`
- **命名空间**: `Scenes.Games.Components`
- **类型**: `DataView<GameAgent>`

### 3.1 序列化字段

| 字段 | 类型 | 说明 |
|------|------|------|
| **chatSample** | `ChatSample` | 旧聊天入口；发送文本、展示历史与回复。 |
| **m_ChatSettings** | `ChatSetting` | 聊天配置：LLM、TTS、STT。 |

### 3.2 生命周期与数据流

- **LoadData(GameAgent data)**  
  - 调用 `base.LoadData(data)`。  
  - 订阅 `Data.RecordTrigger`（Skip(1)）：当收到 `AudioClip` 时调用 `RecognizeAudioClip(clip)`。

- **UnloadData()**  
  - 取消 `RecordTrigger` 订阅后调用 `base.UnloadData()`。

- **RecognizeAudioClip(AudioClip clip)**  
  - 使用 `m_ChatSettings.m_SpeechToText.SpeechToText(clip, DealingTextCallback)` 做语音识别。

- **DealingTextCallback(string _msg)**  
  - 将识别结果作为用户输入自动发送：`chatSample.SendData(_msg)`。

- **UpdatePrompt(string emotion = null)**  
  - 调用 `m_ChatSettings.m_ChatModel.UpdatePrompt(emotion)`，更新 LLM 的 m_Prompt（例如“当前情绪是{emotion}”）。

### 3.3 与 GameAgent 的关系

- **GameAgent.RecordTrigger**（`Reactive<AudioClip>`）：由 UI 侧（如 GameUiView 中录音完成）赋值为当前录制的 `AudioClip`。
- ChatView 订阅该 Reactive，收到 clip 后交给 STT，再通过 `DealingTextCallback` 把文本交给 ChatSample 发送，从而完成「录音 → 识别 → 自动发一条消息」的流程。

---

## 4. ChatSetting 与 ChatSample（依赖库）

### 4.1 ChatSetting

- **路径**: `Assets/Dependencies/Koyou/AiChats/MyAIChatTookit/AIChatTookit/Scripts/Chat/ChatSetting.cs`
- **说明**: 可序列化配置，在 Inspector 中挂在同一场景某物体上，由 ChatView 与 ChatSample 引用。

| 字段 | 类型 | 说明 |
|------|------|------|
| **m_ChatModel** | `LLM` | 对话模型（如 Spark、ChatGPT 等），提供 `PostMsg`、`UpdatePrompt`。 |
| **m_TextToSpeech** | `TTS` | 语音合成，用于播放 AI 回复。 |
| **m_SpeechToText** | `STT` | 语音识别，ChatView 用其处理 `RecordTrigger` 的 AudioClip。 |

### 4.2 ChatSample

- **路径**: `Assets/Dependencies/Koyou/AiChats/MyAIChatTookit/AIChatTookit/Scripts/Chat/ChatSample.cs`
- **说明**: 聊天 UI 与发送逻辑；持有 `ChatSetting`、聊天面板、输入框、发送按钮、历史与气泡 Prefab 等。

| 能力 | 说明 |
|------|------|
| **SendData()** | 无参：用当前输入框文本发送。 |
| **SendData(string _postWord)** | 带参：直接发送指定文本（ChatView 的 DealingTextCallback 使用此接口）。 |
| **LLM 调用** | 通过 `m_ChatSettings.m_ChatModel.PostMsg(_msg, CallBack)` 发送并处理回复（含 TTS 等）。 |

在 Game 场景中，ChatView 只通过 **SendData(string)** 注入识别文本，不直接操作输入框。

---

## 5. 情绪（Emotion）与 UpdatePrompt

- **LLM.UpdatePrompt(string emotion)**（基类 `LLM.cs`）会把 `m_Prompt` 设为类似：  
  `"请你扮演名叫语音助理小糖与我对话，你当前的情绪是{emotion}，请适当表现出此情绪。使用口语化的形式和我对话"`。
- **PadAesPanel** 在以下时机调用 **chatView.UpdatePrompt(emotion: emotionText.text)**：  
  1) 从 PlayerPrefs 加载 PAD 并刷新情感文本后；  
  2) 用户点击确认后（保存 PAD、关闭 Pad 面板、显示 chatInfoGo 后）。  
因此，Game 场景中「Chat」的对话风格会随 Pad 情感选择变化。

---

## 6. 流程简图

```
GameManager.LoadData(GameAgent)
    → chatView.LoadData(data)
        → 订阅 Data.RecordTrigger
        （录音完成时 GameUiView 等设置 RecordTrigger = clip）
    → 收到 AudioClip
        → ChatView.RecognizeAudioClip(clip)
        → m_ChatSettings.m_SpeechToText.SpeechToText(clip, DealingTextCallback)
        → DealingTextCallback(msg) → chatSample.SendData(msg)
        → ChatSample 内部: m_ChatSettings.m_ChatModel.PostMsg(msg, CallBack)
        → 回复经 TTS 等播放

PadAesPanel 确认 / 加载 PAD
    → chatView.UpdatePrompt(emotion: emotionText.text)
    → m_ChatSettings.m_ChatModel.UpdatePrompt(emotion)
```

---

## 7. 相关文件索引

| 类型 | 路径 |
|------|------|
| 场景 | `Assets/Scenes/Game.unity` |
| Chat 视图 | `Assets/Scripts/Scenes/Games/Components/ChatView.cs` |
| 引用 ChatView 的 Manager | `Assets/Scripts/Scenes/Games/GameManager.cs` |
| 引用 ChatView 的 Pad 面板 | `Assets/Scripts/Scenes/Games/Components/PadAesPanel.cs` |
| 录音触发与 RecordTrigger | `Assets/Scripts/Scenes/Games/Components/GameUiView.cs` |
| ViewModel | `Assets/Scripts/Scenes/Games/GameAgent.cs` |
| 聊天配置 | `Assets/Dependencies/Koyou/AiChats/MyAIChatTookit/AIChatTookit/Scripts/Chat/ChatSetting.cs` |
| 聊天 UI 与发送 | `Assets/Dependencies/Koyou/AiChats/MyAIChatTookit/AIChatTookit/Scripts/Chat/ChatSample.cs` |
| LLM 基类（UpdatePrompt / PostMsg） | `Assets/Dependencies/Koyou/AiChats/MyAIChatTookit/AIChatTookit/Scripts/LLM/LLM.cs` |

---

以上为 Game 场景中 Chat 的用法整理，可与 **Docs/Game-Scene-Flow.md**、**Docs/CamView-usage.md** 配合使用。
