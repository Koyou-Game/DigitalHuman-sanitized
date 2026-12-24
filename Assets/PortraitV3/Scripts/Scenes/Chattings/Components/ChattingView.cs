using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Dependencies.Koyou.AiChats.Scripts.Chats;
using Koyou.Commons;
using Koyou.Commons.Components;
using PortraitV3.Scripts.Scenes.Chatings;
using PortraitV3.Scripts.Scenes.Results.Components;
using Scenes.Games.Components;
using UnityEngine;
using UseCases;
using Utils;
using Object = UnityEngine.Object;

namespace Scenes.Chattings.Components
{
    public class ChattingView : DataView<ChattingViewModel>
    {
        #region DataView<ChattingViewModel>

        public override async UniTask LoadData(ChattingViewModel data)
        {
            await base.LoadData(data);
            await livePortraitManager.LoadData(data);
            await chatUiView.LoadData(data);

            var subjectInfo = App.Instance.SubjectInfo;
            var gender = subjectInfo.Gender switch
            {
                "Male" => "男性",
                "Female" => "女性",
                _ => "男性"
            };
            var feeling = subjectInfo.Feeling;

            // 可选：语音助理小糖角色——口语化对话，并表现指定情绪
            // chatAgent.UpdateLlmPrompt($"请你扮演名叫语音助理小糖与我对话，你当前的情绪是开心，请适当表现出此情绪。使用口语化的形式和我对话");
            // 当前：心理咨询师角色——根据主题性别与用户当前情绪，提供缓解情绪的方法
            // var llmPrompt = $"你是一个心理咨询师，性别为{gender}，我现在的情绪是“{feeling}”，请告诉我缓解情绪的方法。";
            var llmPrompt = $"你是一个心理咨询师，性别为{gender}，我现在的情绪是“{feeling}”。" +
                            $"你的回复控制下40字以内。";
            Debug.Log($"[ChattingView] LLM prompt: {llmPrompt}");
            chatAgent.UpdateLlmPrompt(llmPrompt);
            chatAgent.UpdateTtsGender(subjectInfo.Gender);

            var path = subjectInfo.PortraitPath;

            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                Debug.LogWarning($"[ChattingView] PortraitPath invalid or file not found: {path}");
                return;
            }

            var fileData = await File.ReadAllBytesAsync(path);
            var texture = new Texture2D(2, 2);
            if (!texture.LoadImage(fileData))
            {
                Debug.LogWarning("[ChattingView] Failed to load image into Texture2D.");
                Destroy(texture);
                return;
            }

            Data.SourceTexture.Value = texture;
            portraitLm.SetTexture(texture);

            if (resultDocView != null)
                await resultDocView.LoadData(subjectInfo);

            GetAdvice().Forget();
        }

        public override async UniTask UnloadData()
        {
            if (_resultQrTexture != null)
            {
                if (chattingPage1View != null)
                    chattingPage1View.ClearQrCode();
                Destroy(_resultQrTexture);
                _resultQrTexture = null;
            }

            if (Data != null && Data.SourceTexture.Value != null)
            {
                Destroy(Data.SourceTexture.Value);
                Data.SourceTexture.Value = null;
            }

            if (resultDocView != null)
                await resultDocView.UnloadData();

            await chatUiView.UnloadData();
            await livePortraitManager.UnloadData();
            await base.UnloadData();
        }

        #endregion

        #region ChattingView

        [SerializeField] private ChatAgent chatAgent;
        [SerializeField] private LivePortraitManagerV3 livePortraitManager;

        [Space] [SerializeField] private ChatUiView chatUiView;

        [SerializeField] private LiveMesh portraitLm;

        [SerializeField] private ResultDocView resultDocView;

        [SerializeField] private ChattingPage1View chattingPage1View;

        private Texture2D _resultQrTexture;

        private async UniTask GetAdvice()
        {
            var response = await chatAgent.Chat("请给我一些建议，帮助我缓解当前的情绪。限定在50个字左右"); // todo
            Log.N("[ChattingView] Advice from ChatAgent: " + response);
            if (resultDocView != null)
                resultDocView.SetAdviceText(response);

            // 等一帧让 UIToolkit 把更新后的内容画进 Panel 的 RenderTexture
            await UniTask.Delay(500);

            if (resultDocView == null)
                return;

            var rt = resultDocView.GetPanelRenderTexture();
            if (rt == null)
            {
                Log.W("[ChattingView] 无法取得 Result 的 RenderTexture，跳过保存与上传。");
                return;
            }

            var fileName = $"result_snapshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            var savedPath = SaveRenderTextureToPng(rt, fileName);
            if (string.IsNullOrEmpty(savedPath))
            {
                Log.W("[ChattingView] RenderTexture 保存为 PNG 失败。");
                return;
            }

            Log.N($"[ChattingView] 结果页已保存: {savedPath}");

            var url = await OssUploadUseCase.Execute(savedPath);
            Log.N($"[ChattingView] OSS 上传返回 URL: {url ?? "(null)"}");
            // OSS 返回的是带签名的临时 URL。
            
            string qrUrl = url;
            if (!string.IsNullOrEmpty(url))
            {
                try
                {
                    var shortUrl = await XiaoMarkShortUrlUseCase.Execute(url);
                    if (!string.IsNullOrEmpty(shortUrl))
                        qrUrl = shortUrl;
                    else
                        Log.W("[ChattingView] c1n 短链生成失败，二维码将使用 OSS 长链。");
                }
                catch (Exception e)
                {
                    Log.W($"[ChattingView] c1n 短链调用异常，二维码将使用 OSS 长链: {e.Message}");
                }
            }

            Log.N($"[ChattingView] qrUrl: {qrUrl ?? "(null)"}");

            if (string.IsNullOrEmpty(qrUrl))
            {
                Log.W("[ChattingView] 可用于二维码的 URL 为空，跳过二维码生成。");
                return;
            }

            if (chattingPage1View == null)
            {
                Log.W("[ChattingView] chattingPage1View 未绑定，跳过二维码显示。");
                return;
            }

            if (_resultQrTexture != null)
            {
                Destroy(_resultQrTexture);
                _resultQrTexture = null;
                Log.N("[ChattingView] 已释放旧的结果页二维码纹理。");
            }

            _resultQrTexture = QrCodeTextureUtil.CreateFromText(qrUrl);
            if (_resultQrTexture == null)
            {
                Log.W("[ChattingView] 二维码纹理生成失败（QrCodeTextureUtil.CreateFromText 返回 null）。");
                return;
            }

            chattingPage1View.SetQrCode(_resultQrTexture);
            Log.N($"[ChattingView] 结果页二维码已设置，尺寸: {_resultQrTexture.width}x{_resultQrTexture.height}。");
        }

        /// <summary>将 RenderTexture 编码为 PNG 写入临时目录，返回本地路径。</summary>
        private static string SaveRenderTextureToPng(RenderTexture rt, string fileName)
        {
            if (rt == null)
                return null;

            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            try
            {
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
            }
            finally
            {
                RenderTexture.active = null;
            }

            var png = tex.EncodeToPNG();
            Destroy(tex);

            var dir = Path.Combine(Application.temporaryCachePath, "ResultCaptures");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, fileName);
            File.WriteAllBytes(path, png);
            return path;
        }

        #endregion
    }
}