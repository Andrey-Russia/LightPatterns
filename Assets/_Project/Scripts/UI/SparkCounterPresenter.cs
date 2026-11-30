using UnityEngine;
using LightsPattern.Entities.Player;
using TMPro;

namespace LightsPattern.UI
{
    public sealed class SparkCounterPresenter : MonoBehaviour
    {
        [SerializeField] private PickupHandler _pickupHandler;
        [SerializeField] private TMP_Text _counterText;

        private bool _isSubscribed;

        private void OnEnable()
        {
            _pickupHandler.SparkCountChanged += UpdateCounter;
            _isSubscribed = true;

            RefreshCounter();
        }

        private void Start()
        {
            if (_isSubscribed)
            {
                RefreshCounter();
            }
        }

        private void OnDisable()
        {
            if (!_isSubscribed)
            {
                return;
            }

            _pickupHandler.SparkCountChanged -= UpdateCounter;
            _isSubscribed = false;
        }

        private void RefreshCounter()
        {
            UpdateCounter(_pickupHandler.CollectedSparkCount, _pickupHandler.RequiredSparkCount);
        }

        private void UpdateCounter(int collected, int required)
        {
            _counterText.text = $"Искры: {collected} / {required}";
        }
    }
}