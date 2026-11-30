using LightsPattern.Entities.Player;
using UnityEngine;

namespace LightsPattern.Systems
{
    public sealed class SparkPickupEffects : MonoBehaviour
    {
        [SerializeField] private PickupHandler _pickupHandler;
        [SerializeField] private ParticleEffectPool _effectPool;

        private bool _isSubscribed;

        private void OnEnable()
        {
            _pickupHandler.SparkCollected += HandleSparkCollected;
            _isSubscribed = true;
        }

        private void OnDisable()
        {
            if (!_isSubscribed)
            {
                return;
            }

            _pickupHandler.SparkCollected -= HandleSparkCollected;
            _isSubscribed = false;
        }

        private void HandleSparkCollected(Vector3 position)
        {
            _effectPool.Play(position);
        }
    }
}