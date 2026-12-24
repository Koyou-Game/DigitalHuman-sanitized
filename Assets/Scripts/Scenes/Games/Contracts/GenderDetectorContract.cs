using System.Linq;
using Koyou.ComfyUI;
using Newtonsoft.Json.Linq;

namespace Scenes.Games.Contracts
{
    public class GenderDetectorContract : IContractV2<string>
    {
        private readonly string _imagePath;

        #region IContractV2<string>

        public string UpdateWorkflowParameters(string workflow)
        {
            var workflowJson = JObject.Parse(workflow);
            workflowJson["1"]["inputs"]["image"] = _imagePath;
            return workflowJson.ToString();
        }

        // 拿到ComfyUi服务器返回的response，解析出结果
        public string GetResultFromResponse(string response)
        {
            var responseJson = JObject.Parse(response);
            var outputs = responseJson.First.First["outputs"];
            
            var node13Images = outputs["13"]["images"].ToObject<JArray>();
            var node14Images = outputs["14"]["images"].ToObject<JArray>();
            
            return node13Images.Count >= node14Images.Count ? "Male" : "Female";
        }

        #endregion

        #region GenderDetectorContract

        /// <summary>
        /// 
        /// </summary>
        /// <param name="imagePath">上传到ComfyUi服务器后的path</param>
        /// <returns></returns>
        public static GenderDetectorContract From(string imagePath)
        {
            return new GenderDetectorContract(imagePath);
        }

        private GenderDetectorContract(string imagePath)
        {
            _imagePath = imagePath;
        }

        #endregion
    }
}