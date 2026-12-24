using UnityEngine;
using UnityEngine.UI;
using UseCases;

namespace Samples.Scripts
{
    public class TestAliyunGetFaceInfo : MonoBehaviour
    {
        #region MonoBehaviour

        private void Awake()
        {
            getInfoButton.onClick.AddListener(OnGetInfoClicked);
        }

        private void OnDestroy()
        {
            getInfoButton.onClick.RemoveListener(OnGetInfoClicked);
        }

        #endregion

        #region TestAliyunGetFaceInfo

        [SerializeField] private InputField facePathInput;
        [SerializeField] private Button getInfoButton;
        [SerializeField] private Text resultT;

        private async void OnGetInfoClicked()
        {
            var facePath = facePathInput != null ? facePathInput.text : string.Empty;
            var uploadedImageUrl = await OssUploadUseCase.Execute(facePath);
            var info = await GetFaceInfoUseCase.Execute(uploadedImageUrl);
            Debug.Log(
                $"[GetFaceInfo] facePath: {facePath}, genderEn: {info?.GenderEn ?? "(null)"}, age: {info?.Age?.ToString() ?? "(null)"}");
            var emotion = await GetEmotionV2UseCase.Execute(uploadedImageUrl);
            Debug.Log($"[GetEmotion] emotion: {emotion}");
            resultT.text = $"结果: 性别={info?.GenderEn}, 年龄={info?.Age}, 情绪={emotion}";
        }

        #endregion
    }
}