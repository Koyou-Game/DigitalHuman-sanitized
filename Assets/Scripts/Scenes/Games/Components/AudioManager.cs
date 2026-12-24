using UnityEngine;
using System;

namespace Scenes.Games.Components
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        private AudioSource audioSource;
        private float[] audioData;
        private const int SAMPLES = 1024; // 采样数，可以根据需要调整

        // 回调事件，将音频数据传递给订阅者
        public event Action<float[]> OnAudioDataReceived;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            audioData = new float[SAMPLES];
        }

        private void Update()
        {
            if (audioSource.isPlaying)
            {
                // 获取当前音频数据
                audioSource.GetSpectrumData(audioData, 0, FFTWindow.BlackmanHarris);
                
                // 触发回调
                OnAudioDataReceived?.Invoke(audioData);
            }
        }

        // 播放音频
        public void PlayAudio(AudioClip clip)
        {
            if (clip != null)
            {
                audioSource.clip = clip;
                audioSource.Play();
            }
        }

        // 停止音频
        public void StopAudio()
        {
            audioSource.Stop();
        }

        // 暂停音频
        public void PauseAudio()
        {
            audioSource.Pause();
        }

        // 恢复播放
        public void ResumeAudio()
        {
            audioSource.UnPause();
        }
    }
} 