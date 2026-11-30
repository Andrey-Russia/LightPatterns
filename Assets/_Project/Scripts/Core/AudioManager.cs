using LightsPattern;
using UnityEngine;

namespace LightsPattern
{
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _soundSource;

        private SettingsService _settings;

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError("В сцене должен быть один AudioManager.",this);

                enabled = false;
                return;
            }

            if (_musicSource == null || _soundSource == null)
            {
                Debug.LogError("Назначь Music Source и Sound Source в AudioManager.",this);

                enabled = false;
                return;
            }

            Instance = this;

            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.spatialBlend = 0f;

            _soundSource.playOnAwake = false;
            _soundSource.loop = false;
            _soundSource.spatialBlend = 0f;

            _settings = SettingsService.Instance;
        }

        private void OnEnable()
        {
            if (_settings == null)
            {
                return;
            }

            _settings.MasterVolumeChanged += ApplyMasterVolume;
            ApplyMasterVolume(_settings.MasterVolume);
        }

        private void OnDisable()
        {
            if (_settings != null)
            {
                _settings.MasterVolumeChanged -= ApplyMasterVolume;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null)
            {
                _musicSource.Stop();
                _musicSource.clip = null;
                return;
            }

            if (_musicSource.clip == clip && _musicSource.isPlaying)
            {
                return;
            }

            _musicSource.clip = clip;
            _musicSource.Play();
        }

        public void PlaySound(AudioClip clip)
        {
            if (clip != null)
            {
                _soundSource.PlayOneShot(clip);
            }
        }

        private void ApplyMasterVolume(float volume)
        {
            AudioListener.volume = volume;
        }
    }
}