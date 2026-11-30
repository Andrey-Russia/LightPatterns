using System;
using UnityEngine;

namespace LightsPattern
{
    public sealed class SettingsService
    {
        private const string MasterVolumeKey = "MasterVolume";
        private const string FullscreenKey = "Fullscreen";
        private const float DefaultMasterVolume = 0.8f;

        private static SettingsService _instance;

        private float _masterVolume;
        private bool _isFullscreen;

        public static SettingsService Instance => _instance ??= new SettingsService();

        public float MasterVolume => _masterVolume;
        public bool IsFullscreen => _isFullscreen;

        public event Action<float> MasterVolumeChanged;

        private SettingsService()
        {
            _masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey,DefaultMasterVolume));

            _isFullscreen = PlayerPrefs.GetInt(FullscreenKey,Screen.fullScreen ? 1 : 0) == 1;

            Screen.fullScreen = _isFullscreen;
        }

        private static void ResetInstance()
        {
            _instance = null;
        }

        public void SetMasterVolume(float volume)
        {
            volume = Mathf.Clamp01(volume);

            if (Mathf.Approximately(_masterVolume, volume))
            {
                return;
            }

            _masterVolume = volume;

            MasterVolumeChanged?.Invoke(_masterVolume);
        }

        public void SetFullscreen(bool isFullscreen)
        {
            if (_isFullscreen == isFullscreen)
            {
                return;
            }

            _isFullscreen = isFullscreen;
            Screen.fullScreen = _isFullscreen;
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(MasterVolumeKey, _masterVolume);
            PlayerPrefs.SetInt(FullscreenKey, _isFullscreen ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}