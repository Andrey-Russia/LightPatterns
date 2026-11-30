using LightsPattern;
using LightsPattern.Entities.Player;
using UnityEngine;

namespace LightsPattern.Entities.Pickup
{
    public sealed class ExitTrigger : MonoBehaviour
    {
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private PickupHandler _pickupHandler;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        [SerializeField] private Color _lockedColor = new Color(0.4f, 0.2f, 0.2f);

        [SerializeField] private Color _unlockedColor = new Color(0.4f, 1f, 0.6f);

        private bool _isSubscribed;

        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        private void OnEnable()
        {
            _pickupHandler.SparkGoalReached += UpdateAppearance;
            _isSubscribed = true;

            UpdateAppearance();
        }

        private void OnDisable()
        {
            if (!_isSubscribed)
            {
                return;
            }

            _pickupHandler.SparkGoalReached -= UpdateAppearance;
            _isSubscribed = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryFinishLevel(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryFinishLevel(other);
        }

        private void TryFinishLevel(Collider2D other)
        {
            if (!isActiveAndEnabled ||!_gameManager.IsPlaying || !_pickupHandler.HasEnoughSparks)
            {
                return;
            }

            PickupHandler enteringPlayer = other.GetComponentInParent<PickupHandler>();

            if (enteringPlayer != _pickupHandler)
            {
                return;
            }

            _gameManager.Win();
        }

        private void UpdateAppearance()
        {
            _spriteRenderer.color = _pickupHandler.HasEnoughSparks ? _unlockedColor : _lockedColor;
        }
    }
}