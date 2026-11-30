using LightsPattern.Entities.Player;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace LightsPattern.UI
{
    public sealed class LightBarPresenter : MonoBehaviour
    {
        [SerializeField] private PlayerLightController _playerLight;
        [SerializeField] private Slider _lightBar;

        private bool _isSubscribed;

        private void OnEnable()
        {
            _lightBar.minValue = 0;
            _lightBar.maxValue = 1;
            _lightBar.wholeNumbers = false;
            _lightBar.interactable = false;

            _playerLight.ChargeChanged += UpdateBar;
            _isSubscribed = true;

            UpdateBar(_playerLight.NormalizedCharge);
        }

        private void Start()
        {
            if (_isSubscribed)
            {
                UpdateBar(_playerLight.NormalizedCharge);
            }
        }

        private void OnDisable()
        {
            if (!_isSubscribed)
            {
                return;
            }

            _playerLight.ChargeChanged -= UpdateBar;
            _isSubscribed = false;
        }

        private void UpdateBar(float normalizedCharge)
        {
            _lightBar.SetValueWithoutNotify(normalizedCharge);
        }
    }
}