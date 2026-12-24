using System.Collections.Generic;
using System.Linq;
using Koyou.Reactives;
using PortraitV3.Scripts.Utils;
using Scenes.GuideQuestions.Components;
using UnityEngine;
using UseCases;

namespace PortraitV3.Scripts.Entities
{
    /// <summary>
    /// 受试者的信息
    ///
    /// 大致是人脸，12个选项，等
    /// </summary>
    public class SubjectInfo
    {
        private const string KeyGender = "SubjectInfo_Gender";
        private const string KeyEmotion = "SubjectInfo_Emotion";
        private const string KeyFeeling = "SubjectInfo_Feeling";
        private const string KeyPortraitPath = "SubjectInfo_PortraitPath";
        private const string KeyQuestionValues = "SubjectInfo_QuestionValues";
        private const string KeyFacePath = "SubjectInfo_FacePath";

        private const int QuestionValuesLength = 12;

        public SubjectInfo()
        {
            _gender = "Male";
            _emotion = "平静";
            _feeling = "温和";
            _portraitPath = "C:/Applications/ComfyUI_windows_portable/ComfyUI/output/ComfyUI_00905_.png";
            _questionValues = new int[QuestionValuesLength];
            _facePath = "";
        }

        /// <summary>
        /// 从 PlayerPrefs 加载缓存。需在 Unity 生命周期内调用（如 App.Awake），不要在构造函数中调用。
        /// </summary>
        public void LoadFromCache()
        {
            _gender = PlayerPrefs.GetString(KeyGender, "Male");
            _emotion = PlayerPrefs.GetString(KeyEmotion, "平静");
            _feeling = PlayerPrefs.GetString(KeyFeeling, "温和");
            _portraitPath = PlayerPrefs.GetString(KeyPortraitPath, "C:/Applications/ComfyUI_windows_portable/ComfyUI/output/ComfyUI_00905_.png");
            _questionValues = LoadQuestionValuesFromCache();
            _facePath = PlayerPrefs.GetString(KeyFacePath, "");
        }

        private static int[] LoadQuestionValuesFromCache()
        {
            var raw = PlayerPrefs.GetString(KeyQuestionValues, "");
            if (string.IsNullOrEmpty(raw)) return new int[QuestionValuesLength];
            var parts = raw.Split(',');
            if (parts.Length != QuestionValuesLength) return new int[QuestionValuesLength];
            var arr = new int[QuestionValuesLength];
            for (var i = 0; i < QuestionValuesLength; i++)
            {
                if (!int.TryParse(parts[i].Trim(), out var v)) return new int[QuestionValuesLength];
                arr[i] = v;
            }

            return arr;
        }

        private static void SaveQuestionValuesToCache(int[] values)
        {
            if (values == null || values.Length < QuestionValuesLength) return;
            var raw = string.Join(",", values.Take(QuestionValuesLength));
            PlayerPrefs.SetString(KeyQuestionValues, raw);
            PlayerPrefs.Save();
        }

        #region Guide页面的输入

        /// <summary>
        /// 受试者人脸截图（Texture2D）
        ///
        /// 这是在 GuideFace 中设值的 
        /// </summary>
        public Texture2D FaceTexture;

        /// <summary>结果页摘要段落（空则保留 UXML 默认文案）。</summary>
        public string SummaryText { get; set; }

        /// <summary>结果页建议列表（空则保留 UXML 默认文案）。</summary>
        public string AdviceText { get; set; }

        private int[] _questionValues;

        /// <summary>
        /// 引导问题页中所有问题的 value 数组
        ///
        /// 这是在 GuideQuestions 中设值的
        /// 赋值时会缓存到本地。
        /// </summary>
        public int[] QuestionValues
        {
            get => _questionValues ??= new int[QuestionValuesLength];
            set
            {
                _questionValues = value != null && value.Length >= QuestionValuesLength
                    ? value.Take(QuestionValuesLength).ToArray()
                    : new int[QuestionValuesLength];
                SaveQuestionValuesToCache(_questionValues);
            }
        }

        #endregion

        #region 计算出的结果 Loading 页面的处理

        private string _facePath;

        /// <summary>
        /// 测试用人脸图片路径
        /// 赋值时会缓存到本地。
        /// </summary>
        public string facePath
        {
            get => _facePath;
            set
            {
                _facePath = value ?? "";
                PlayerPrefs.SetString(KeyFacePath, _facePath);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// PAD值 (Pleasure, Arousal, Dominance)
        ///
        /// 这是在 GuideLoading 中根据 QuestionValues 计算得出的
        /// </summary>
        public Reactive<Vector3> Pad { get; } = new();

        private string _gender;
        private string _emotion;
        private string _feeling;
        private string _portraitPath;

        /// <summary>
        /// 性别（如 "Male" / "Female"）
        ///
        /// 这是在 GuideLoading 中通过 GetGenderUseCase 根据人脸图片得出的
        /// 赋值时会缓存到本地。
        /// </summary>
        public string Gender
        {
            get => _gender;
            set
            {
                _gender = value ?? "Male";
                PlayerPrefs.SetString(KeyGender, _gender);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// 表情
        ///
        /// 情感提示（由人脸图片经情感检测得出）
        /// 这是在 GuideLoading 中通过 GetEmotionV2UseCase 根据人脸图片得出的
        /// 赋值时会缓存到本地。
        /// </summary>
        public string Emotion
        {
            get => _emotion;
            set
            {
                _emotion = value ?? "平静";
                PlayerPrefs.SetString(KeyEmotion, _emotion);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// 主观情绪
        ///
        /// 通过PAD测出来的
        /// 赋值时会缓存到本地。
        /// </summary>
        public string Feeling
        {
            get => _feeling;
            set
            {
                _feeling = value ?? "温和";
                PlayerPrefs.SetString(KeyFeeling, _feeling);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// 面部表情（<see cref="Emotion"/>，与 <see cref="GetEmotionV2UseCase"/> 中文一致）与主观感受（<see cref="Feeling"/>，与 <see cref="PadUtil"/> 最近邻名称一致）组合的展示用语（当前为四字）。
        /// 未命中表时返回「情志交织」；嘟嘴/鬼脸及英文 expression 会先归一到七种主表情再查表。
        /// </summary>
        public string GetEmotionFeelingLabel()
        {
            var emotionKey = NormalizeEmotionKeyForFourWord(_emotion);
            var feelingKey = string.IsNullOrWhiteSpace(_feeling) ? "温和" : _feeling.Trim();
            if (EmotionFeelingFourWords.TryGetValue((emotionKey, feelingKey), out var label))
                return label;
            return "情志交织";
        }

        /// <summary>
        /// 生成的肖像图片路径
        ///
        /// 这是在 GuideLoading 中通过 GeneratePortraitUseCase 根据 Gender 和 Emotion 生成的
        /// 赋值时会缓存到本地。
        /// </summary>
        public string PortraitPath
        {
            get => _portraitPath;
            set
            {
                _portraitPath = value ?? "";
                PlayerPrefs.SetString(KeyPortraitPath, _portraitPath);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// 肖像生成主色（六位十六进制、无 #）。由 <see cref="QuestionValues"/> 算 PAD，再经 <see cref="PadToner.GetColorFromPad"/>，与 <c>GuideLoadingPage1View.ShowPage</c> 一致。
        /// 当前场景无 <see cref="PadToner"/> 实例时返回空字符串。
        /// </summary>
        public string PortraitColorHex
        {
            get
            {
                if (!TryGetPadFromQuestionValues(out var pad))
                    return "";
                var toner = PadToner.Instance;
                if (toner == null)
                    return "";
                var color = toner.GetColorFromPad(pad);
                return GeneratePortraitV3UseCase.GetColorHex(color);
            }
        }

        /// <summary>
        /// 情绪图形符号（与 <see cref="GeneratePortraitV3UseCase.GetShapeSymbolFromPad"/> 一致；prompt 仍用 <see cref="GeneratePortraitV3UseCase.GetShapeFromPad"/> 中文描述）。
        /// </summary>
        public string PortraitShape
        {
            get
            {
                if (!TryGetPadFromQuestionValues(out var pad))
                    return "";
                return GeneratePortraitV3UseCase.GetShapeSymbolFromPad(pad);
            }
        }

        /// <summary>与 GuideLoading 中相同的 PAD 来源：<see cref="QuestionValues"/> → <see cref="PadUtil.ToPad"/>（结果页等场景可优先于 <see cref="Pad"/> 内存值使用）。</summary>
        public bool TryGetPadFromQuestionValues(out Vector3 pad)
        {
            pad = default;
            var q = _questionValues;
            if (q == null || q.Length < QuestionValuesLength)
                return false;
            var floats = q.Take(QuestionValuesLength).Select(x => (float)x).ToArray();
            pad = PadUtil.ToPad(floats);
            return true;
        }

        #region EmotionFeelingFourWords

        /// <summary>与 <see cref="GetEmotionV2UseCase"/> 返回的中文表情及 <see cref="PadUtil.GetFeeling"/> 的 14 种名称对齐。</summary>
        private static string NormalizeEmotionKeyForFourWord(string emotion)
        {
            if (string.IsNullOrWhiteSpace(emotion))
                return "平静";
            var t = emotion.Trim();
            switch (t.ToLowerInvariant())
            {
                case "neutral": return "平静";
                case "happiness": return "高兴";
                case "surprise": return "惊讶";
                case "sadness": return "伤心";
                case "anger": return "生气";
                case "disgust": return "厌恶";
                case "fear": return "害怕";
                case "pouty": return "平静";
                case "grimace": return "高兴";
            }

            return t switch
            {
                "嘟嘴" => "平静",
                "鬼脸" => "高兴",
                _ => t
            };
        }

        private static readonly Dictionary<(string Emotion, string Feeling), string> EmotionFeelingFourWords = new()
        {
            // 平静 × 14（PadFeelings 顺序）
            { ("平静", "喜悦"), "和颜悦色" },
            { ("平静", "乐观"), "从容达观" },
            { ("平静", "轻松"), "悠然自得" },
            { ("平静", "惊奇"), "处变不惊" },
            { ("平静", "温和"), "心平气和" },
            { ("平静", "依赖"), "安之若素" },
            { ("平静", "无聊"), "百无聊赖" },
            { ("平静", "悲伤"), "黯然神伤" },
            { ("平静", "恐惧"), "惴惴不安" },
            { ("平静", "焦虑"), "外静内忧" },
            { ("平静", "藐视"), "冷眼旁观" },
            { ("平静", "厌恶"), "淡然疏离" },
            { ("平静", "愤懑"), "隐忍不发" },
            { ("平静", "敌意"), "不动声色" },
            // 高兴
            { ("高兴", "喜悦"), "心花怒放" },
            { ("高兴", "乐观"), "欢天喜地" },
            { ("高兴", "轻松"), "满面春风" },
            { ("高兴", "惊奇"), "惊喜交加" },
            { ("高兴", "温和"), "春风满面" },
            { ("高兴", "依赖"), "相濡以沫" },
            { ("高兴", "无聊"), "强颜欢笑" },
            { ("高兴", "悲伤"), "苦中作乐" },
            { ("高兴", "恐惧"), "惊险刺激" },
            { ("高兴", "焦虑"), "喜中隐忧" },
            { ("高兴", "藐视"), "得意洋洋" },
            { ("高兴", "厌恶"), "似笑非笑" },
            { ("高兴", "愤懑"), "怨里带笑" },
            { ("高兴", "敌意"), "笑里藏刀" },
            // 惊讶
            { ("惊讶", "喜悦"), "喜出望外" },
            { ("惊讶", "乐观"), "眼前一亮" },
            { ("惊讶", "轻松"), "受宠若惊" },
            { ("惊讶", "惊奇"), "目瞪口呆" },
            { ("惊讶", "温和"), "诧异平和" },
            { ("惊讶", "依赖"), "惊疑不定" },
            { ("惊讶", "无聊"), "惊诧莫名" },
            { ("惊讶", "悲伤"), "惊愕悲恸" },
            { ("惊讶", "恐惧"), "惊恐万状" },
            { ("惊讶", "焦虑"), "心慌意乱" },
            { ("惊讶", "藐视"), "不屑一顾" },
            { ("惊讶", "厌恶"), "惊诧嫌恶" },
            { ("惊讶", "愤懑"), "惊怒交加" },
            { ("惊讶", "敌意"), "剑拔弩张" },
            // 伤心
            { ("伤心", "喜悦"), "悲喜交加" },
            { ("伤心", "乐观"), "苦乐参半" },
            { ("伤心", "轻松"), "悲中释怀" },
            { ("伤心", "惊奇"), "悲愕交加" },
            { ("伤心", "温和"), "凄婉动人" },
            { ("伤心", "依赖"), "依依不舍" },
            { ("伤心", "无聊"), "郁郁寡欢" },
            { ("伤心", "悲伤"), "悲痛欲绝" },
            { ("伤心", "恐惧"), "悲怯交加" },
            { ("伤心", "焦虑"), "忧心忡忡" },
            { ("伤心", "藐视"), "哀怒交加" },
            { ("伤心", "厌恶"), "悲厌交集" },
            { ("伤心", "愤懑"), "悲愤填膺" },
            { ("伤心", "敌意"), "悲愤交加" },
            // 生气
            { ("生气", "喜悦"), "哭笑不得" },
            { ("生气", "乐观"), "怒其不争" },
            { ("生气", "轻松"), "强压怒火" },
            { ("生气", "惊奇"), "怒不可遏" },
            { ("生气", "温和"), "怒容满面" },
            { ("生气", "依赖"), "恼怒纠缠" },
            { ("生气", "无聊"), "无名火起" },
            { ("生气", "悲伤"), "悲愤交加" },
            { ("生气", "恐惧"), "惊怒交加" },
            { ("生气", "焦虑"), "气急败坏" },
            { ("生气", "藐视"), "嗤之以鼻" },
            { ("生气", "厌恶"), "恼羞成怒" },
            { ("生气", "愤懑"), "怒火中烧" },
            { ("生气", "敌意"), "怒目而视" },
            // 厌恶（面部）
            { ("厌恶", "喜悦"), "啼笑皆非" },
            { ("厌恶", "乐观"), "嫌乐参半" },
            { ("厌恶", "轻松"), "鄙夷自适" },
            { ("厌恶", "惊奇"), "惊诧嫌恶" },
            { ("厌恶", "温和"), "冷眼温和" },
            { ("厌恶", "依赖"), "嫌弃依赖" },
            { ("厌恶", "无聊"), "索然无味" },
            { ("厌恶", "悲伤"), "厌世伤情" },
            { ("厌恶", "恐惧"), "又怕又嫌" },
            { ("厌恶", "焦虑"), "焦躁嫌恶" },
            { ("厌恶", "藐视"), "冷眼鄙视" },
            { ("厌恶", "厌恶"), "深恶痛绝" },
            { ("厌恶", "愤懑"), "恼羞成怒" },
            { ("厌恶", "敌意"), "切齿痛恨" },
            // 害怕
            { ("害怕", "喜悦"), "又怕又喜" },
            { ("害怕", "乐观"), "战战兢兢" },
            { ("害怕", "轻松"), "心有余悸" },
            { ("害怕", "惊奇"), "惊恐万状" },
            { ("害怕", "温和"), "胆怯温和" },
            { ("害怕", "依赖"), "畏缩依附" },
            { ("害怕", "无聊"), "胆寒无神" },
            { ("害怕", "悲伤"), "忧伤恐惧" },
            { ("害怕", "恐惧"), "惊恐万状" },
            { ("害怕", "焦虑"), "心惊胆战" },
            { ("害怕", "藐视"), "强装镇定" },
            { ("害怕", "厌恶"), "又怕又嫌" },
            { ("害怕", "愤懑"), "惊恐愤懑" },
            { ("害怕", "敌意"), "敌意森然" },
        };

        #endregion

        #endregion
    }
}