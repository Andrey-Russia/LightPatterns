using LightsPattern.Entities.Player;
using TMPro;
using UnityEngine;

namespace LightsPattern.UI
{
    public sealed class LowChargeWarning : MonoBehaviour
    {
        [SerializeField] private PlayerLightController _playerLight;
        [SerializeField] private TMP_Text _warningText;

        [SerializeField] private float _lowChargeThreshold = 0.2f;

        [SerializeField] private Color _lowChargeColor = new Color(1f, 0.8f, 0.3f);

        [SerializeField] private Color _emptyChargeColor = new Color(1f, 0.4f, 0.4f);

        private bool _isSubscribed;

        private void OnEnable()
        {
            _playerLight.ChargeChanged += UpdateWarning;
            _isSubscribed = true;

            UpdateWarning(_playerLight.NormalizedCharge);
        }

        private void Start()
        {
            if (_isSubscribed)
            {
                UpdateWarning(_playerLight.NormalizedCharge);
            }
        }

        private void OnDisable()
        {
            if (_isSubscribed)
            {
                _playerLight.ChargeChanged -= UpdateWarning;
                _isSubscribed = false;
            }

            if (_warningText != null)
            {
                _warningText.enabled = false;
            }
        }

        private void UpdateWarning(float normalizedCharge)
        {
            if (normalizedCharge > _lowChargeThreshold)
            {
                _warningText.enabled = false;
                return;
            }

            bool isEmpty = normalizedCharge <= 0f;

            _warningText.text = isEmpty ? "Лампа погасла! Избегай теней и найди искру" : "Мало света! Собери искры";

            _warningText.color = isEmpty ? _emptyChargeColor : _lowChargeColor;

            _warningText.enabled = true;
        }
    }
}