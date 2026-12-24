using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Koyou.ComfyUI;
using Koyou.Commons;
using Koyou.Commons.Components;
using Koyou.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UseCases;
using Utils;

// 添加引用

namespace Scenes.Games.Components
{
    public class GameUiView : DataView<GameAgent>
    {
        #region MonoBehaviour

        private void Start()
        {
            TogglePadPanel();
        }

        #endregion

        #region DataView<GameViewModel>

        private ComfyUiResponseListener _responseListener;

        public override async UniTask LoadData(GameAgent data)
        {
            await base.LoadData(data);

            // 加载缓存的生成文本
            LoadGenerateText();
            // 加载上次生成的图片
            await LoadLastGeneratedImage();

            // 添加按钮点击事件
            generateBtn?.AddClickAsyncListener(OnGenerateButtonClicked);
            sendBtn?.AddClickAsyncListener(OnSendButtonClicked);
            padBtn?.onClick.AddListener(TogglePadPanel);

            // 创建并添加ComfyUI响应监听器
            _responseListener = new ComfyUiResponseListener(this);
            ComfyUiWebSocket.Instance.AddResponseListener(_responseListener);

            // 添加语音按钮事件注册
            RegisterVoiceButtonEvents();
        }

        public override async UniTask UnloadData()
        {
            // 先移除ComfyUI响应监听（与加载顺序相反）
            ComfyUiWebSocket.Instance.RemoveResponseListener(_responseListener);
            _responseListener = null;

            // 移除按钮点击事件
            generateBtn?.RemoveClickAsyncListener(OnGenerateButtonClicked);
            sendBtn?.RemoveClickAsyncListener(OnSendButtonClicked);
            if (padBtn != null)
            {
                padBtn.onClick.RemoveListener(TogglePadPanel);
            }

            // 移除语音按钮事件
            if (voiceBtn != null && voiceBtn.GetComponent<EventTrigger>() != null)
            {
                Destroy(voiceBtn.GetComponent<EventTrigger>());
            }

            await base.UnloadData();
        }

        #endregion

        #region GameUiView

        // 用于存储输入文本的PlayerPrefs键
        private const string KeyGenerateText = "GenerateInputText";

        // 添加用于存储图片路径的键
        private const string KeyImagePath = "LastGeneratedImagePath";

        // --------------------------- pad ---------------------------

        [SerializeField] private PadAesPanel padAesPanel;
        [SerializeField] private GameObject chatInfoGo;

        // --------------------------- generate ---------------------------

        [SerializeField] private GameObject generateGo;
        [SerializeField] private TMP_InputField positivePromptIf;
        [SerializeField] private Button generateBtn;

        // --------------------------- chat ---------------------------

        [Space] [SerializeField] private GameObject chatGo;
        [SerializeField] private TMP_InputField chatIf;
        [SerializeField] private Button sendBtn;
        [SerializeField] private Button voiceBtn;
        [SerializeField] private TMP_Text recordTips;

        // --------------------------- hud --------------------------- 

        [Space] [SerializeField] private Signal comfyUiSignal;
        [SerializeField] private Signal flpSignal; // todo connect处理

        [Space] [SerializeField] private Button padBtn;

        // --------------------------- end ---------------------------

        // 添加语音输入相关字段
        [Space] [SerializeField] private VoiceInputs voiceInputs;

        [Space] [SerializeField] private RawImage camRawImage;


        private bool isRecording = false;

        /// <summary>
        /// 基于 PAD 的 A 的值（-4,4）选择对应提示值
        /// </summary>
        private string[] aPrompts =
        {
            "(red hair:0.90) AND (blue hair:0.10),(sharp angled eyebrows:1.00),",
            "(vibrant red hair:0.80) AND (blue hair:0.20),(sharp angled eyebrows:0.85),",
            "(rich red hair:0.70) AND ( blue hair:0.30),(sharp angled eyebrows:0.70),",
            "(red hair:0.60) AND (blue hair:0.40),(sharp angled eyebrows:0.55),",
            "(red hair:0.50) AND (blue hair:0.50),(sharp angled eyebrows:0.40) ,",
            "(red hair:0.40) AND (blue hair:0.60),(sharp angled eyebrows:0.25),",
            "(red hair:0.30) AND ( blue hair:0.70),(sharp angled eyebrows:0.10),",
            "(red hair:0.20) AND ( blue hair:0.80),(sharp angled eyebrows:0.05),",
            "(red hair:0.10) AND (blue hair:0.90),sharp angled eyebrows:0.01),",
        };

        [Serializable]
        public class FaceResult
        {
            public string expression; // 表情
            public float expression_confidence; // 表情置信度
            public string gender; // 性别
            public float gender_confidence; // 性别置信度
            public int age; // 年龄
            public float age_confidence; // 年龄置信度
            public string mask; // 是否戴口罩
            public float mask_confidence; // 戴口罩置信度
            public string glasses; // 是否戴眼镜
            public float glasses_confidence; // 戴眼镜置信度
            public string hat; // 是否戴帽子
            public float hat_confidence; // 戴帽子置信度
            public string beard; // 是否有胡子
            public float beard_confidence; // 胡子置信度
        }

        // 内部响应监听器类
        private class ComfyUiResponseListener : ComfyUiWebSocket.IResponseListener
        {
            private readonly GameUiView _owner;

            public ComfyUiResponseListener(GameUiView owner)
            {
                _owner = owner;
            }

            public void OnResponseReceived(string response)
            {
                // 收到任何响应都表示ComfyUI在线
                Debug.Log("ComfyUI is online, received response: " + response);

                // 将comfyUiSignal的State设置为Success
                if (_owner.comfyUiSignal != null)
                {
                    _owner.comfyUiSignal.State = Signal.SignalState.Success;
                }

                // 在这里可以更新UI或通知ViewModel ComfyUI的在线状态
                // 例如：
                // _owner.Data.SetComfyUIOnline(true);
            }
        }

        private void TogglePadPanel()
        {
            padAesPanel.gameObject.SetActive(true);
            // padBtn.gameObject.SetActive(false);
            chatInfoGo.SetActive(false);
        }

        private async UniTask OnGenerateButtonClicked()
        {
            // string emotionPromptFromCam2 = await GetEmotionV2UseCase.Execute(savedPath);
            // Log.N($"emotionPromptFromCam:{emotionPromptFromCam2}");
            // return;

            // 处理生成按钮点击事件
            Debug.Log("Generate button clicked");

            // 获取输入文本
            string prompt = positivePromptIf != null ? positivePromptIf.text : string.Empty;

            // 缓存原始输入文本
            SaveGenerateText(prompt);

            // 将摄像头画面保存为 PNG，供性别识别使用
            Texture2D texture2D = WebCamUtil.ToTexture2D(camRawImage.texture as WebCamTexture);
            if (texture2D == null)
            {
                Debug.LogError("Failed to convert WebCamTexture to Texture2D");
                return;
            }

            string savedPath = SaveTextureAsPNG(texture2D, "camera_image.png");
            if (string.IsNullOrEmpty(savedPath))
            {
                Debug.LogError("Failed to save texture as PNG");
                return;
            }

            // 获取性别提示（共通）
            string genderPrompt = await GetGenderUseCase.Execute(Data.GetGenderDetectorWorkflow(), savedPath);
            Log.N($"genderPrompt:{genderPrompt}");
            prompt = Prompt.Combine(prompt, genderPrompt);

            // 获取摄像头中的情感提示
            string emotionPromptFromCam = await GetEmotionV2UseCase.Execute(savedPath);
            Log.N($"emotionPromptFromCam:{emotionPromptFromCam}");
            //先不加摄像头识别情绪
            //prompt = Prompt.Combine(prompt, emotionPromptFromCam);

            // 获取当前情感的英文名  由PAD获取到的情感提示
            var currentEmotion = await padAesPanel.GetCurrentEmotionAsync();
            string emotionEn = currentEmotion?.nameEn;
            Log.N($"emotionEn:{emotionEn}");

            // 合并prompt和emotion+PAD
            prompt = Prompt.Combine(prompt, emotionEn);

            var pad = padAesPanel.GetPad();
            Log.N($"pad:{pad}");


            Log.N($"组合后的prompt:{prompt}");

            var filename = Data.GenerateWorkflowFilename;
            Log.N($"Using workflow file: {filename}");
            if (!filename.EndsWith(".json")) filename += ".json";
            var workflow = FileUtil.ReadStreamingAssetsFile(filename) ?? throw new Exception("workflow file not found");
            Log.N($"json:{workflow}");

            var filePath = await GeneratePortraitUseCase.Execute(workflow, prompt);

            // 缓存文件路径
            SaveImagePath(filePath);

            // 加载并显示图片
            var texture = await LoadImageToTexture(filePath);
            Data.ImageTexture.Value = texture;
        }

        // 保存Texture2D为PNG文件
        private string SaveTextureAsPNG(Texture2D texture, string fileName = "temp.png")
        {
            if (texture == null)
            {
                Debug.LogError("Texture is null");
                return null;
            }

            // 确保目录存在
            string directory = Path.Combine(Application.temporaryCachePath, "ComfyUI");
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 生成完整的文件路径
            string filePath = Path.Combine(directory, fileName);

            try
            {
                // 将Texture2D转换为PNG字节数组
                byte[] pngData = texture.EncodeToPNG();

                // 保存到文件
                File.WriteAllBytes(filePath, pngData);

                Debug.Log($"Texture saved as PNG: {filePath}");
                return filePath;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save texture as PNG: {e.Message}");
                return null;
            }
        }

        private async UniTask<Texture2D> LoadImageToTexture(string filePath)
        {
            // 从本地文件加载texture
            var fileData = await File.ReadAllBytesAsync(filePath);
            var texture = new Texture2D(2, 2);
            texture.LoadImage(fileData);

            return texture;
        }

        // 保存生成文本到PlayerPrefs
        private void SaveGenerateText(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                PlayerPrefs.SetString(KeyGenerateText, text);
                PlayerPrefs.Save();
            }
        }

        // 从PlayerPrefs加载生成文本
        private void LoadGenerateText()
        {
            if (positivePromptIf != null && PlayerPrefs.HasKey(KeyGenerateText))
            {
                string savedText = PlayerPrefs.GetString(KeyGenerateText);
                positivePromptIf.text = savedText;
            }
        }

        // 保存图片路径到PlayerPrefs
        private void SaveImagePath(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                PlayerPrefs.SetString(KeyImagePath, filePath);
                PlayerPrefs.Save();
            }
        }

        // 加载上次生成的图片
        private async UniTask LoadLastGeneratedImage()
        {
            if (PlayerPrefs.HasKey(KeyImagePath))
            {
                string savedPath = PlayerPrefs.GetString(KeyImagePath);
                if (File.Exists(savedPath))
                {
                    Log.N($"Loading last generated image from: {savedPath}");
                    var texture = await LoadImageToTexture(savedPath);
                    Data.ImageTexture.Value = texture;
                }
            }
        }

        private async UniTask OnSendButtonClicked()
        {
            // 处理发送按钮点击事件
            Debug.Log("Send button clicked");

            // test
            // 这里尝试测试 LipSync

            // 触发SendButtonTrigger通知GameView
            // Data.PlayTrigger.Value = null;

            return;

            // 获取聊天输入文本
            string message = chatIf != null ? chatIf.text : string.Empty;

            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            // 清空输入框
            if (chatIf != null)
            {
                chatIf.text = string.Empty;
            }

            // 模拟异步操作
            await UniTask.Delay(1000);
        }

        private void RegisterVoiceButtonEvents()
        {
            if (voiceBtn == null || voiceBtn.GetComponent<EventTrigger>() != null)
                return;

            EventTrigger trigger = voiceBtn.gameObject.AddComponent<EventTrigger>();

            // 添加按钮按下事件
            EventTrigger.Entry pointDownEntry = new EventTrigger.Entry();
            pointDownEntry.eventID = EventTriggerType.PointerDown;
            pointDownEntry.callback = new EventTrigger.TriggerEvent();

            // 添加按钮松开事件
            EventTrigger.Entry pointUpEntry = new EventTrigger.Entry();
            pointUpEntry.eventID = EventTriggerType.PointerUp;
            pointUpEntry.callback = new EventTrigger.TriggerEvent();

            // 添加委托事件
            pointDownEntry.callback.AddListener(delegate { StartRecord(); });
            pointUpEntry.callback.AddListener(delegate { StopRecord(); });

            trigger.triggers.Add(pointDownEntry);
            trigger.triggers.Add(pointUpEntry);
        }

        private void StartRecord()
        {
            if (voiceInputs == null) return;

            isRecording = true;
            if (recordTips != null)
            {
                recordTips.text = "Recording...";
            }

            voiceInputs.StartRecordAudio();
        }

        private void StopRecord()
        {
            if (voiceInputs == null || !isRecording) return;

            isRecording = false;
            if (recordTips != null)
            {
                recordTips.text = "Recognizing...";
            }

            voiceInputs.StopRecordAudio(OnRecordComplete);
        }

        private void OnRecordComplete(AudioClip audioClip)
        {
            if (audioClip == null) return;

            // 这里可以实现语音识别的逻辑
            // 如果有语音识别服务,可以在这里调用
            // 识别完成后可以自动填充到 chatIf 中
            Debug.Log("录音完成,音频长度: " + audioClip.length);

            if (recordTips != null)
            {
                recordTips.text = "Hold to record";
            }

            // m_ChatSettings.m_SpeechToText.SpeechToText(_audioClip, DealingTextCallback);
            Data.RecordTrigger.Value = audioClip;
        }

        #endregion
    }
}