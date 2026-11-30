using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace LightsPattern
{
    [DisallowMultipleComponent]
    public sealed class MenuController : MonoBehaviour
    {
        [SerializeField] private GameObject _mainMenuPanel;
        [SerializeField] private SettingsPanelController _settingsPanel;

        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        [SerializeField] private string _gameSceneName = "Game";
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _clickSound;

        private bool _isLoading;

        private void Awake()
        {
            Time.timeScale = 1f;

            _mainMenuPanel.SetActive(true);
            _settingsPanel.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _playButton.onClick.AddListener(Play);
            _settingsButton.onClick.AddListener(OpenSettings);
            _quitButton.onClick.AddListener(Quit);

            _settingsPanel.BackRequested += CloseSettings;
        }

        private void Start()
        {
            AudioManager.Instance.PlayMusic(_menuMusic);
            SelectButton(_playButton);
        }

        private void OnDisable()
        {
            _playButton.onClick.RemoveListener(Play);
            _settingsButton.onClick.RemoveListener(OpenSettings);
            _quitButton.onClick.RemoveListener(Quit);

            _settingsPanel.BackRequested -= CloseSettings;
        }

        private void Update()
        {
            if (!_isLoading && _settingsPanel.gameObject.activeSelf && IsEscapePressed())
            {
                _settingsPanel.RequestBack();
            }
        }

        private void Play()
        {
            if (_isLoading)
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(_gameSceneName))
            {
                Debug.LogError($"—цена '{_gameSceneName}' не добавлена в сборку.",this);

                return;
            }

            _isLoading = true;

            PlayClick();

            _playButton.interactable = false;
            _settingsButton.interactable = false;
            _quitButton.interactable = false;

            SettingsService.Instance.Save();

            SceneManager.LoadSceneAsync(_gameSceneName);
        }

        private void OpenSettings()
        {
            if (_isLoading)
            {
                return;
            }

            PlayClick();

            _mainMenuPanel.SetActive(false);
            _settingsPanel.gameObject.SetActive(true);
            _settingsPanel.FocusFirstControl();
        }

        private void CloseSettings()
        {
            _settingsPanel.gameObject.SetActive(false);
            _mainMenuPanel.SetActive(true);

            SelectButton(_settingsButton);
        }

        private void Quit()
        {
            PlayClick();
            SettingsService.Instance.Save();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void PlayClick()
        {
            AudioManager.Instance.PlaySound(_clickSound);
        }

        private void SelectButton(Button button)
        {
            if (EventSystem.current == null)
            {
                return;
            }

            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }

        private bool IsEscapePressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null &&
                   Keyboard.current.escapeKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Escape);
#else
            return false;
#endif
        }
    }
}