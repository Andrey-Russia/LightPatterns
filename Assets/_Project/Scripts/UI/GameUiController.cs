using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LightsPattern
{
    public sealed class GameUiController : MonoBehaviour
    {
        [SerializeField] private GameManager _gameManager;

        [SerializeField] private GameObject _hudPanel;
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private SettingsPanelController _settingsPanel;

        [SerializeField] private Button _pauseButton;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;


        [Header("Victory")]
        [SerializeField] private GameObject _victoryPanel;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _victoryMainMenuButton;

        [Header("Defeat")]
        [SerializeField] private GameObject _defeatPanel;
        [SerializeField] private Button _defeatRestartButton;
        [SerializeField] private Button _defeatMainMenuButton;

        [SerializeField] private AudioClip _gameMusic;
        [SerializeField] private AudioClip _clickSound;

        private void OnEnable()
        {
            _gameManager.StateChanged += ApplyState;
            _settingsPanel.BackRequested += _gameManager.CloseSettings;

            _pauseButton.onClick.AddListener(Pause);
            _resumeButton.onClick.AddListener(Resume);
            _settingsButton.onClick.AddListener(OpenSettings);
            _mainMenuButton.onClick.AddListener(ReturnToMainMenu);

            _restartButton.onClick.AddListener(RestartLevel);
            _victoryMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            _defeatRestartButton.onClick.AddListener(RestartLevel);
            _defeatMainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }

        private void Start()
        {
            AudioManager.Instance.PlayMusic(_gameMusic);
            ApplyState(_gameManager.State);
        }

        private void OnDisable()
        {
            _gameManager.StateChanged -= ApplyState;
            _settingsPanel.BackRequested -= _gameManager.CloseSettings;

            _pauseButton.onClick.RemoveListener(Pause);
            _resumeButton.onClick.RemoveListener(Resume);
            _settingsButton.onClick.RemoveListener(OpenSettings);
            _mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);

            _restartButton.onClick.RemoveListener(RestartLevel);
            _victoryMainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
            _defeatRestartButton.onClick.RemoveListener(RestartLevel);
            _defeatMainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        }

        private void Update()
        {
            if (!IsEscapePressed())
            {
                return;
            }

            switch (_gameManager.State)
            {
                case GameState.Playing:
                    Pause();
                    break;

                case GameState.Paused:
                    Resume();
                    break;

                case GameState.Settings:
                    _settingsPanel.RequestBack();
                    break;
            }
        }

        private void ApplyState(GameState state)
        {
            _hudPanel.SetActive(state == GameState.Playing);
            _pausePanel.SetActive(state == GameState.Paused);

            _settingsPanel.gameObject.SetActive(state == GameState.Settings);

            _victoryPanel.SetActive(state == GameState.Won);
            _defeatPanel.SetActive(state == GameState.Lost);

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }

            switch (state)
            {
                case GameState.Paused:
                    SelectControl(_resumeButton);
                    break;

                case GameState.Settings:
                    _settingsPanel.FocusFirstControl();
                    break;

                case GameState.Won:
                    SelectControl(_restartButton);
                    break;

                case GameState.Lost:
                    SelectControl(_defeatRestartButton);
                    break;
            }
        }

        private void Pause()
        {
            PlayClick();
            _gameManager.Pause();
        }

        private void Resume()
        {
            PlayClick();
            _gameManager.Resume();
        }

        private void OpenSettings()
        {
            PlayClick();
            _gameManager.OpenSettings();
        }

        private void ReturnToMainMenu()
        {
            PlayClick();
            _gameManager.ReturnToMainMenu();
        }

        private void PlayClick()
        {
            AudioManager.Instance.PlaySound(_clickSound);
        }

        private void RestartLevel()
        {
            PlayClick();
            _gameManager.RestartLevel();
        }

        private void SelectControl(Selectable control)
        {
            if (EventSystem.current == null || control == null)
            {
                return;
            }

            EventSystem.current.SetSelectedGameObject(control.gameObject);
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