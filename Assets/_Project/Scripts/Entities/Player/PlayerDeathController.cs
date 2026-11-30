using System.Collections.Generic;
using System;
using LightsPattern.Entities.Enemy;
using UnityEngine;

namespace LightsPattern.Entities.Player
{
    public sealed class PlayerDeathController : MonoBehaviour
    {
        [SerializeField] private PlayerBalance _balance;
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private PlayerLightController _playerLight;
        [SerializeField] private PlayerStateMachine _stateMachine;
        [SerializeField] private AudioClip _deathSound;

        private readonly HashSet<Collider2D> _shadowContacts = new HashSet<Collider2D>();

        private float _exposureTime;

        public float NormalizedExposure => _balance == null ? 0f : Mathf.Clamp01(_exposureTime / _balance.ShadowExposureDuration);

        public event Action<float> ExposureChanged;

        private void Awake()
        {
            if (_balance == null || _gameManager == null || _playerLight == null || _stateMachine == null)
            {
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (!_stateMachine.CanControl)
            {
                return;
            }

            _shadowContacts.RemoveWhere(IsInactiveCollider);

            if (_playerLight.Charge > 0f || _shadowContacts.Count == 0)
            {
                SetExposureTime(0f);
                return;
            }

            SetExposureTime(
                Mathf.Min(_exposureTime + Time.deltaTime, _balance.ShadowExposureDuration));

            if (_exposureTime >= _balance.ShadowExposureDuration)
            {
                Die();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            RegisterShadow(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            RegisterShadow(other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_shadowContacts.Remove(other) && _shadowContacts.Count == 0)
            {
                SetExposureTime(0f);
            }
        }

        private void OnDisable()
        {
            _shadowContacts.Clear();
            SetExposureTime(0f);
        }

        private void RegisterShadow(Collider2D other)
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            EnemyAI enemy = other.GetComponentInParent<EnemyAI>();

            if (enemy == null || !enemy.isActiveAndEnabled)
            {
                return;
            }

            _shadowContacts.Add(other);
        }

        private bool IsInactiveCollider(Collider2D collider)
        {
            return collider == null || !collider.isActiveAndEnabled;
        }

        private void Die()
        {
            _stateMachine.Die();
            _gameManager.Lose();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound(_deathSound);
            }
        }

        private void SetExposureTime(float exposureTime)
        {
            exposureTime = Mathf.Max(0f, exposureTime);

            if (_exposureTime == exposureTime)
            {
                return;
            }

            _exposureTime = exposureTime;

            ExposureChanged?.Invoke(NormalizedExposure);
        }
    }
}