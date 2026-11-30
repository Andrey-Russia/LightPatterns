using System;
using LightsPattern;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace LightsPattern.Entities.Player
{
    public sealed class PlayerLightController : MonoBehaviour
    {
        [SerializeField] private PlayerBalance _balance;
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private Light2D _light;
        [SerializeField] private PlayerStateMachine _stateMachine;

        private float _charge;

        public float Charge => _charge;
        public float NormalizedCharge => _balance == null ? 0f : _charge / _balance.MaximumCharge;
        public float CurrentLightRadius => _light.pointLightOuterRadius * Mathf.Abs(_light.transform.lossyScale.x);
        public float CurrentLightIntensity => _light.intensity;
        public float NormalizedBrightness => Mathf.Clamp01(_light.intensity / Mathf.Max(0.01f, _balance.GlowingIntensity));

        public bool IsGlowing {  get; private set; }

        public event Action<float> ChargeChanged;
        public event Action LightDepleted;

        private void Awake()
        {
            _charge = _balance.MaximumCharge;
            IsGlowing = false;

            ApplyLight(_balance.NormalRadius, _balance.NormalIntensity);
        }

        private void Update()
        {
            if (!_stateMachine.CanControl)
            {
                IsGlowing = false;
                return;
            }

            Keyboard keyboard = Keyboard.current;

            IsGlowing = Application.isFocused && keyboard != null && keyboard.spaceKey.isPressed && _charge > 0f;

            float drainRate = IsGlowing ? _balance.GlowingDrainRate : _balance.NormalDrainRate;

            SetCharge(_charge - drainRate * Time.deltaTime);

            if (_charge <= 0f)
            {
                IsGlowing = false;
            }

            UpdateLight();
        }

        private void OnDisable()
        {
            IsGlowing = false;
        }

        public void AddCharge(float amount)
        {
            if (amount <= 0f || !_stateMachine.CanControl)
            {
                return;
            }

            SetCharge(_charge + amount);
        }

        private void SetCharge(float charge)
        {
            charge = Mathf.Clamp(charge, 0f, _balance.MaximumCharge);

            if (_charge == charge)
            {
                return;
            }

            bool hadCharge = _charge > 0f;

            _charge = charge;

            ChargeChanged?.Invoke(NormalizedCharge);

            if (hadCharge && _charge <= 0f)
            {
                LightDepleted?.Invoke();
            }
        }

        private void UpdateLight()
        {
            float radius = IsGlowing ? _balance.GlowingRadius : _balance.NormalRadius;

            float intensity = IsGlowing ? _balance.GlowingIntensity : _balance.NormalIntensity;

            radius *= NormalizedCharge;
            intensity *= NormalizedCharge;

            float interpolation = 1f - Mathf.Exp(-_balance.LightTransitionSpeed * Time.deltaTime);

            float currentRadius = Mathf.Lerp(_light.pointLightOuterRadius, radius, interpolation);

            float currentIntensity = Mathf.Lerp(_light.intensity, intensity, interpolation);

            ApplyLight(currentRadius, currentIntensity);
        }

        private void ApplyLight(float radius, float intensity)
        {
            _light.pointLightOuterRadius = radius;
            _light.pointLightInnerRadius = radius * 0.35f;
            _light.intensity = intensity;
        }
    }
}