using System;
using System.IO;
using System.Text;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Koyou.Commons.Components;
using PortraitV3.Scripts.Entities;
using Scenes.GuideQuestions.Components;
using UnityEngine;
using UnityEngine.UIElements;

namespace PortraitV3.Scripts.Scenes.Results.Components
{
    /// <summary>
    /// Binds to UIDocument (ResultVt) and updates UI from <see cref="SubjectInfo"/>.
    /// Attach to the same GameObject as UIDocument.
    /// </summary>
    public class ResultDocView : DataView<SubjectInfo>
    {
        private const string LogTag = "[ResultDocView]";

        #region MonoBehaviour

        private void Awake()
        {
            var doc = _uiDocument != null ? _uiDocument : GetComponent<UIDocument>();
            if (doc == null)
            {
                Log.W($"{LogTag} 未找到 UIDocument，无法绑定 UI。");
                return;
            }

            _root = doc.rootVisualElement;
            if (_root == null)
            {
                Log.W($"{LogTag} UIDocument.rootVisualElement 为空，可能尚未生成树。");
                return;
            }

            _mainTitle = _root.Q<Label>("MainTitle");
            _headerFaceValue = _root.Q<Label>("HeaderFaceValue");
            _headerSubjectiveValue = _root.Q<Label>("HeaderSubjectiveValue");
            _headerColorValue = _root.Q<Label>("HeaderColorValue");
            _headerShapeValue = _root.Q<Label>("HeaderShapeValue");
            _adviceText = _root.Q<Label>("AdviceText");
            _portrait = _root.Q<VisualElement>("Portrait");
            _titleAccentDot = _root.Q<VisualElement>("TitleAccentDot");
            /* rootVisualElement 常为 Unity 的 UIDocument-container；UXML 里 name=Container 的 resultPageRoot 才是外圈底 */
            _container = _root.Q<VisualElement>("Container");
            if (_container == null)
            {
                Log.W($"{LogTag} 未找到 name=Container，PAD 背景将绑在 rootVisualElement（{_root.name}）。");
                _container = _root;
            }

            EnsurePortraitSquareLayout();

            LogMissingUxmlRefs();
            Log.N($"{LogTag} Awake 完成，已解析 UXML 控件。");
        }

        #endregion


        #region DataView<SubjectInfo>

        public override async UniTask LoadData(SubjectInfo data)
        {
            await base.LoadData(data);

            if (data == null)
            {
                Log.W($"{LogTag} LoadData: SubjectInfo 为空，跳过。");
                return;
            }

            if (_root == null)
            {
                Log.W($"{LogTag} LoadData: _root 为空（UIDocument 未就绪？），跳过。");
                return;
            }

            ApplyContainerBackgroundFromPad(data);

            SetLabel(_mainTitle, data.GetEmotionFeelingLabel());

            var face = data.Emotion;
            var subjective = data.Feeling;
            var headerFace = string.IsNullOrEmpty(face) ? "平静" : face;
            var headerSubjective = string.IsNullOrEmpty(subjective) ? "温和" : subjective;

            SetLabel(_headerFaceValue, headerFace);
            SetLabel(_headerSubjectiveValue, headerSubjective);
            ApplyHeaderColorFromHex(_headerColorValue, data.PortraitColorHex ?? "");
            var shape = string.IsNullOrEmpty(data.PortraitShape) ? "◇" : data.PortraitShape;
            SetLabel(_headerShapeValue, shape);

            if (!string.IsNullOrEmpty(data.AdviceText))
                SetLabel(_adviceText, data.AdviceText);

            var faceForBg = data.FaceTexture;
            if (faceForBg == null && !string.IsNullOrEmpty(data.PortraitPath) && File.Exists(data.PortraitPath))
            {
                if (_portraitBgTexture != null)
                {
                    Destroy(_portraitBgTexture);
                    _portraitBgTexture = null;
                }

                var bytes = await File.ReadAllBytesAsync(data.PortraitPath);
                var tex = new Texture2D(2, 2);
                if (tex.LoadImage(bytes))
                    faceForBg = _portraitBgTexture = tex;
                else
                {
                    Log.W($"{LogTag} PortraitPath 文件无法解码为图片: {data.PortraitPath}");
                    Destroy(tex);
                }
            }

            if (_portrait != null && faceForBg != null)
                _portrait.style.backgroundImage = new StyleBackground(faceForBg);

            Log.N($"{LogTag} LoadData 完成 — Emotion={headerFace}, Feeling={headerSubjective}, " +
                  $"Advice={(string.IsNullOrEmpty(data.AdviceText) ? "无" : "有")}, " +
                  $"FaceBg={(faceForBg != null ? "有" : "无")}");
        }

        public override async UniTask UnloadData()
        {
            if (_portraitBgTexture != null)
            {
                Destroy(_portraitBgTexture);
                _portraitBgTexture = null;
            }

            if (_container != null)
                _container.style.backgroundImage = new StyleBackground();
            if (_containerGradientTexture != null)
            {
                Destroy(_containerGradientTexture);
                _containerGradientTexture = null;
            }

            if (_titleAccentDot != null)
            {
                _titleAccentDot.style.backgroundImage = new StyleBackground();
                /* 与 MainStyleSheet.uss .resultTitleDot 默认 background-color 一致，避免卸载后内联透明盖住 USS */
                _titleAccentDot.style.backgroundColor = new StyleColor(new Color(140f / 255f, 190f / 255f, 240f / 255f, 1f));
            }

            if (_titleAccentDotTexture != null)
            {
                Destroy(_titleAccentDotTexture);
                _titleAccentDotTexture = null;
            }

            await base.UnloadData();
            Log.N($"{LogTag} UnloadData 完成。");
        }

        #endregion

        #region ResultDocView

        [SerializeField] private UIDocument _uiDocument;

        private VisualElement _root;
        private VisualElement _container;
        private Label _mainTitle;
        private Label _headerFaceValue;
        private Label _headerSubjectiveValue;
        private Label _headerColorValue;
        private Label _headerShapeValue;
        private Label _adviceText;
        private VisualElement _portrait;
        private VisualElement _titleAccentDot;

        /// <summary>从 <see cref="SubjectInfo.PortraitPath"/> 加载、仅用于 <c>Portrait</c> 背景的纹理（与 <see cref="SubjectInfo.FaceTexture"/> 引导人脸截图区分）。</summary>
        private Texture2D _portraitBgTexture;

        /// <summary><see cref="ApplyContainerBackgroundFromPad"/> 生成的 Container 背景纹理（当前为纯色；若恢复渐变可再改为两色），需在卸载时销毁。</summary>
        private Texture2D _containerGradientTexture;

        /// <summary><see cref="TitleAccentDot"/> 的 PAD 纯色块（用纹理而非 backgroundColor，与 Container 一致、避免 USS 覆盖内联色不生效）。</summary>
        private Texture2D _titleAccentDotTexture;

        private static void SetLabel(Label label, string text)
        {
            if (label == null)
                return;
            label.text = text ?? string.Empty;
        }

        /// <summary>
        /// 当前结果页 UIToolkit 的渲染目标（与 <see cref="UIDocument.panelSettings"/> 的 Target Texture 一致，工程中一般为 ResultRt）。
        /// </summary>
        public RenderTexture GetPanelRenderTexture()
        {
            var doc = _uiDocument != null ? _uiDocument : GetComponent<UIDocument>();
            if (doc == null || doc.panelSettings == null)
            {
                Log.W($"{LogTag} GetPanelRenderTexture: UIDocument 或 PanelSettings 为空。");
                return null;
            }

            return doc.panelSettings.targetTexture;
        }

        /// <summary>运行时更新「建议」文案（如来自 LLM），并写回当前绑定的 <see cref="SubjectInfo"/>。</summary>
        public void SetAdviceText(string text)
        {
            if (_adviceText == null)
            {
                Log.W($"{LogTag} SetAdviceText: AdviceText 控件未绑定，跳过。");
                return;
            }

            var s = text ?? string.Empty;
            SetLabel(_adviceText, s);
            if (Data != null)
                Data.AdviceText = s;

            var preview = s.Length > 120 ? s.Substring(0, 120) + "…" : s;
            Log.N($"{LogTag} SetAdviceText 已更新（{s.Length} 字）: {preview}");
        }

        private void LogMissingUxmlRefs()
        {
            var sb = new StringBuilder();
            void AddIfNull(string name, VisualElement ve)
            {
                if (ve == null)
                    sb.Append(name).Append(", ");
            }

            AddIfNull("MainTitle", _mainTitle);
            AddIfNull("HeaderFaceValue", _headerFaceValue);
            AddIfNull("HeaderSubjectiveValue", _headerSubjectiveValue);
            AddIfNull("HeaderColorValue", _headerColorValue);
            AddIfNull("HeaderShapeValue", _headerShapeValue);
            AddIfNull("AdviceText", _adviceText);
            AddIfNull("Portrait", _portrait);
            AddIfNull("TitleAccentDot", _titleAccentDot);

            if (sb.Length == 0)
                return;

            sb.Length -= 2;
            Log.W($"{LogTag} UXML 中未找到控件: {sb}");
        }

        /// <summary>
        /// TitleAccentDot：用纹理表现 <c>PadToner.Instance.GetColorFromPad(pad)</c> 的纯色（避免仅设 backgroundColor 时 USS 仍盖住的问题）；PAD 优先 <see cref="SubjectInfo.TryGetPadFromQuestionValues"/>，否则 <see cref="SubjectInfo.Pad"/>。
        /// Container：当前与圆点相同为<strong>纯色</strong>底（暂去掉竖直渐变，便于看效果）；仍用纹理路径与 USS 解耦。
        /// </summary>
        private void ApplyContainerBackgroundFromPad(SubjectInfo data)
        {
            if (_root != null)
            {
                var namedContainer = _root.Q<VisualElement>("Container");
                if (namedContainer != null)
                    _container = namedContainer;
            }

            if (_container == null)
            {
                Log.W($"{LogTag} ApplyContainerBackgroundFromPad: _container 为 null，跳过。");
                return;
            }

            var toner = PadToner.Instance;
            if (toner == null)
            {
                Log.W($"{LogTag} PadToner 实例不存在，Container 保持 UXML 背景。");
                return;
            }

            var padFromQuestions = data.TryGetPadFromQuestionValues(out var pad);
            if (!padFromQuestions)
                pad = data.Pad.Value;
            var color = toner.GetColorFromPad(pad);
            var padSource = padFromQuestions ? "QuestionValues→PadUtil.ToPad" : "SubjectInfo.Pad.Value";

            Log.N($"{LogTag} ApplyContainerBackgroundFromPad 输入: pad来源={padSource} pad=({pad.x:F3},{pad.y:F3},{pad.z:F3}) " +
                  $"GetColorFromPad={color} (rgba {color.r:F3},{color.g:F3},{color.b:F3},{color.a:F3})");

            if (_titleAccentDot == null && _root != null)
                _titleAccentDot = _root.Q<VisualElement>("TitleAccentDot");
            if (_titleAccentDot != null)
            {
                _titleAccentDot.style.backgroundImage = new StyleBackground();
                if (_titleAccentDotTexture != null)
                {
                    Destroy(_titleAccentDotTexture);
                    _titleAccentDotTexture = null;
                }

                _titleAccentDotTexture = CreateVerticalGradientTexture(color, color);
                _titleAccentDot.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                _titleAccentDot.style.backgroundImage = new StyleBackground(_titleAccentDotTexture);
                _titleAccentDot.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;

                Log.N($"{LogTag} TitleAccentDot: name={_titleAccentDot.name} " +
                      $"内联 style.backgroundColor=全透明(0,0,0,0) " +
                      $"style.backgroundImage=竖直同色纹理 CreateVerticalGradientTexture(top=bottom={color}) " +
                      $"纹理尺寸={_titleAccentDotTexture.width}x{_titleAccentDotTexture.height} " +
                      $"unityBackgroundScaleMode=StretchToFill " +
                      $"resolvedStyle.backgroundColor={_titleAccentDot.resolvedStyle.backgroundColor}");
            }
            else
                Log.W($"{LogTag} TitleAccentDot 未解析到，跳过圆点着色。");

            /* 先从样式上摘掉旧图再 Destroy，否则会出现「已销毁纹理仍绑在 backgroundImage」的黄块占位图。 */
            _container.style.backgroundImage = new StyleBackground();
            if (_containerGradientTexture != null)
            {
                Destroy(_containerGradientTexture);
                _containerGradientTexture = null;
            }

            _containerGradientTexture = CreateVerticalGradientTexture(color, color);
            _container.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
            _container.style.backgroundImage = new StyleBackground(_containerGradientTexture);
            _container.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;

            Log.N($"{LogTag} Container: name={_container.name} " +
                  $"内联 style.backgroundColor=全透明(0,0,0,0) " +
                  $"style.backgroundImage=竖直同色纹理(无渐变) top=bottom={color} " +
                  $"纹理尺寸={_containerGradientTexture.width}x{_containerGradientTexture.height} " +
                  $"unityBackgroundScaleMode=StretchToFill " +
                  $"resolvedStyle.backgroundColor={_container.resolvedStyle.backgroundColor}");
        }

        /// <summary>2021.3 USS 无可靠 aspect-ratio，用布局宽度同步高度为正方形。</summary>
        private void EnsurePortraitSquareLayout()
        {
            if (_portrait == null)
                return;
            _portrait.RegisterCallback<GeometryChangedEvent>(OnPortraitGeometryChanged);
        }

        private void OnPortraitGeometryChanged(GeometryChangedEvent evt)
        {
            if (_portrait == null)
                return;
            var w = evt.newRect.width;
            if (w < 1f)
                return;
            if (Mathf.Abs(evt.newRect.height - w) > 0.5f)
                _portrait.style.height = w;
        }

        /// <summary>纹理底行对应界面下方、顶行对应界面上方。</summary>
        private static Texture2D CreateVerticalGradientTexture(Color top, Color bottom, int height = 256)
        {
            const int width = 1;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            for (var y = 0; y < height; y++)
            {
                var t = height <= 1 ? 0f : y / (float)(height - 1);
                var c = Color.Lerp(bottom, top, t);
                tex.SetPixel(0, y, c);
            }

            tex.Apply(false, true);
            return tex;
        }

        /// <summary>情绪色彩：按肖像主色着色「★」；无有效 hex 时沿用 UXML 默认蓝。</summary>
        private static void ApplyHeaderColorFromHex(Label label, string htmlRgb6)
        {
            if (label == null)
                return;

            const float defR = 61f / 255f;
            const float defG = 61f / 255f;
            const float defB = 178f / 255f;
            var fallback = new StyleColor(new Color(defR, defG, defB));

            var raw = htmlRgb6?.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                label.style.color = fallback;
                return;
            }

            var withHash = raw.StartsWith("#") ? raw : "#" + raw;
            if (ColorUtility.TryParseHtmlString(withHash, out var c))
                label.style.color = new StyleColor(c);
            else
                label.style.color = fallback;
        }

        #endregion
    }
}
