using System;
using LightsPattern;
using LightsPattern.Core;
using UnityEngine;

namespace LightsPattern.Entities.Player
{
    public sealed class PickupHandler : MonoBehaviour
    {
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private PlayerLightController _playerLight;
        [SerializeField] private LevelData _levelData;
        [SerializeField] private AudioClip _pickupSound;

        private int _collectedSparkCount;
        private bool _isInitialized;

        public int CollectedSparkCount => _collectedSparkCount;

        public int RequiredSparkCount => _levelData == null ? 0 : _levelData.RequiredSparkCount;

        public bool HasEnoughSparks => RequiredSparkCount > 0 && _collectedSparkCount >= RequiredSparkCount;

        public event Action<int, int> SparkCountChanged;
        public event Action SparkGoalReached;
        public event Action<Vector3> SparkCollected;

        private void Awake()
        {
            _isInitialized = true;
        }

        public bool TryCollectSpark(Vector3 position)
        {
            if (!_isInitialized || !isActiveAndEnabled || !_gameManager.IsPlaying)
            {
                return false;
            }

            bool hadEnoughSparks = HasEnoughSparks;

            _playerLight.AddCharge(_levelData.ChargePerSpark);

            _collectedSparkCount = Mathf.Min(_collectedSparkCount + 1, RequiredSparkCount);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound(_pickupSound);
            }

            SparkCountChanged?.Invoke(_collectedSparkCount, RequiredSparkCount);

            if (!hadEnoughSparks && HasEnoughSparks)
            {
                SparkGoalReached?.Invoke();
            }
            SparkCollected?.Invoke(position);

            return true;
        }
    }
}