using System;
using LightsPattern.Core;
using UnityEngine;

namespace LightsPattern.Entities.Player
{
    public enum PlayerState
    {
        Idle,
        Moving,
        Glowing,
        Dying
    }

    [DisallowMultipleComponent]
    public sealed class PlayerStateMachine : MonoBehaviour
    {
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerLightController _playerLight;

        private PlayerState _state = PlayerState.Idle;
        private bool _isInitialized;

        public PlayerState State => _state;

        public bool IsDying => _state == PlayerState.Dying;

        public bool CanControl => _isInitialized && isActiveAndEnabled && _gameManager.IsPlaying && !IsDying;

        public event Action<PlayerState> StateChanged;

        private void Awake()
        {
            if (_gameManager == null || _movement == null || _playerLight == null)
            {

                enabled = false;
                return;
            }

            _isInitialized = true;
        }

        private void LateUpdate()
        {
            if (!CanControl)
            {
                return;
            }

            if (_playerLight.IsGlowing)
            {
                ChangeState(PlayerState.Glowing);
                return;
            }

            ChangeState(_movement.IsMoving ? PlayerState.Moving : PlayerState.Idle);
        }

        public void Die()
        {
            if (!CanControl)
            {
                return;
            }

            ChangeState(PlayerState.Dying);
        }

        private void ChangeState(PlayerState state)
        {
            if (_state == state)
            {
                return;
            }

            if (IsDying)
            {
                return;
            }

            _state = state;

            StateChanged?.Invoke(_state);
        }

        [ContextMenu("Debug/Print Player State")]
        private void PrintState()
        {
            Debug.Log($"Player state: {_state}", this);
        }
    }
}