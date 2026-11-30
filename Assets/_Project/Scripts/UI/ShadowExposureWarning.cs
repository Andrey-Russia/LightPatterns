using LightsPattern.Entities.Player;
using TMPro;
using UnityEngine;

namespace LightsPattern.UI
{
    public sealed class ShadowExposureWarning : MonoBehaviour
    {
        [SerializeField] private PlayerDeathController _deathController;
        [SerializeField] private TMP_Text _warningText;

        private bool _isSubscribed;

        private void OnEnable()
        {
            _deathController.ExposureChanged += UpdateWarning;
            _isSubscribed = true;

            UpdateWarning(_deathController.NormalizedExposure);
        }

        private void Start()
        {
            if (_isSubscribed)
            {
                UpdateWarning(_deathController.NormalizedExposure);
            }
        }

        private void OnDisable()
        {
            if (_isSubscribed)
            {
                _deathController.ExposureChanged -= UpdateWarning;
                _isSubscribed = false;
            }

            if (_warningText != null)
            {
                _warningText.enabled = false;
            }
        }

        private void UpdateWarning(float normalizedExposure)
        {
            _warningText.enabled = normalizedExposure > 0f;
        }
    }
}