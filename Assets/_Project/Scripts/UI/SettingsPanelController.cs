using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LightsPattern
{
    public sealed class SettingsPanelController : MonoBehaviour
    {
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private Toggle _fullscreenToggle;
        [SerializeField] private Button _backButton;
        [SerializeField] private AudioClip _clickSound;

        private SettingsService _settings;

        public event Action BackRequested;

        private void OnEnable()
        {
            _settings = SettingsService.Instance;

            _volumeSlider.SetValueWithoutNotify(_settings.MasterVolume);

            _fullscreenToggle.SetIsOnWithoutNotify(_settings.IsFullscreen);

            _volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);

            _fullscreenToggle.onValueChanged.AddListener(HandleFullscreenChanged);

            _backButton.onClick.AddListener(RequestBack);
        }

        private void OnDisable()
        {
            _volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);

            _fullscreenToggle.onValueChanged.RemoveListener(HandleFullscreenChanged);

            _backButton.onClick.RemoveListener(RequestBack);

            _settings?.Save();
        }

        public void FocusFirstControl()
        {
            if (EventSystem.current == null)
            {
                return;
            }

            EventSystem.current.SetSelectedGameObject(null);

            EventSystem.current.SetSelectedGameObject(
                _volumeSlider.gameObject);
        }

        public void RequestBack()
        {
            AudioManager.Instance.PlaySound(_clickSound);
            BackRequested?.Invoke();
        }

        private void HandleVolumeChanged(float volume)
        {
            _settings.SetMasterVolume(volume);
        }

        private void HandleFullscreenChanged(bool isFullscreen)
        {
            _settings.SetFullscreen(isFullscreen);
        }
    }
}