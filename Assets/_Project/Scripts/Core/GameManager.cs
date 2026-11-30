using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightsPattern
{
    public enum GameState
    {
        Playing,
        Paused,
        Settings,
        Won,
        Lost,
        Loading
    }
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private string _menuSceneName = "MainMenu";

        public GameState State { get; private set; } = GameState.Playing;

        public bool IsPlaying => State == GameState.Playing;

        public event Action<GameState> StateChanged;

        private void Awake()
        {
            Time.timeScale = 1f;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        public void Pause()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            ChangeState(GameState.Paused);
        }

        public void Resume()
        {
            if (State != GameState.Paused)
            {
                return;
            }

            ChangeState(GameState.Playing);
        }

        public void OpenSettings()
        {
            if (State != GameState.Paused)
            {
                return;
            }

            ChangeState(GameState.Settings);
        }

        public void CloseSettings()
        {
            if (State != GameState.Settings)
            {
                return;
            }

            ChangeState(GameState.Paused);
        }

        public void ReturnToMainMenu()
        {
            if (State != GameState.Paused && State != GameState.Won && State != GameState.Lost)
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(_menuSceneName))
            {
                return;
            }

            SettingsService.Instance.Save();

            ChangeState(GameState.Loading);

            SceneManager.LoadSceneAsync(_menuSceneName);
        }

        private void ChangeState(GameState state)
        {
            if (State == state)
            {
                return;
            }

            State = state;

            Time.timeScale = State == GameState.Playing ? 1f : 0f;

            StateChanged?.Invoke(State);
        }

        public void Win()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            ChangeState(GameState.Won);
        }

        public void RestartLevel()
        {
            if (State != GameState.Won && State != GameState.Lost)
            {
                return;
            }

            ChangeState(GameState.Loading);

            SceneManager.LoadSceneAsync(
                SceneManager.GetActiveScene().buildIndex);
        }

        public void Lose()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            ChangeState(GameState.Lost);
        }
    }
}