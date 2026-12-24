using System.Linq;
using System.Text.RegularExpressions;
using Koyou.ComfyUI;
using Koyou.Commons;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Scenes.Games.Contracts
{
    public class EmotionDetectContract : IContractV2<string>
    {
        private string _uploadImage;

        public EmotionDetectContract(string uploadImage)
        {
            _uploadImage = uploadImage;
        }

        public string UpdateWorkflowParameters(string workflow)
        {
            var workflowObj = JObject.Parse(workflow);
            var node2 = workflowObj["2"] as JObject;
            if (node2 != null)
            {
                node2["inputs"]["image"] = _uploadImage;
            }

            var result = workflowObj.ToString(Formatting.None);
            return result;
        }

        //comfyui 基于摄像头拿到的情绪返回值
        public string GetResultFromResponse(string response)
        {
            Log.N($"emotion GetResultFromResponse:{response}");
            var root = JObject.Parse(response);
            // 取第一个属性（uuid）
            var firstProp = root.Properties().FirstOrDefault();
            if (firstProp == null) return null;

            var outputs = firstProp.Value["outputs"];
            if (outputs == null) return null;

            var node3 = outputs["3"];
            if (node3 == null) return null;

            var textArr = node3["text"] as JArray;
            if (textArr == null || textArr.Count == 0) return null;

            var innerJson = textArr[0]?.ToString();
            if (string.IsNullOrEmpty(innerJson)) return null;

            // 替换单引号为双引号
            innerJson = innerJson.Replace("'", "\"");

            // 替换元组为数组
            innerJson = Regex.Replace(innerJson, @"\((\d+),\s*(\d+)\)", "[$1, $2]");

            var arr = JArray.Parse(innerJson);
            var obj = arr[0]?[0] as JObject;
            
            var result = obj?["dominant_emotion"]?.ToString();
            return result;
        }
    }
}