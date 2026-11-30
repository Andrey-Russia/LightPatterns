using UnityEngine;

namespace LightsPattern.Entities.Player
{
    [CreateAssetMenu(fileName = "PlayerBalance", menuName = "Light Patterns/Balance/Player")]
    public sealed class PlayerBalance : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField] private float _movementSpeed = 4f;

        [Header("Charge")]
        [SerializeField] private float _maximumCharge = 100f;
        [SerializeField] private float _normalDrainRate = 2f;
        [SerializeField] private float _glowingDrainRate = 8f;

        [Header("Normal Light")]
        [SerializeField] private float _normalRadius = 2f;
        [SerializeField] private float _normalIntensity = 0.6f;

        [Header("Glowing Light")]
        [SerializeField] private float _glowingRadius = 5f;
        [SerializeField] private float _glowingIntensity = 1.8f;

        [Header("Transition")]
        [SerializeField] private float _lightTransitionSpeed = 8f;

        [Header("Death")]
        [SerializeField] private float _shadowExposureDuration = 1f;


        public float MovementSpeed => _movementSpeed;
        public float MaximumCharge => Mathf.Max(1f, _maximumCharge);
        public float NormalDrainRate => _normalDrainRate;
        public float GlowingDrainRate => _glowingDrainRate;

        public float NormalRadius => _normalRadius;
        public float NormalIntensity => _normalIntensity;
        public float GlowingRadius => _glowingRadius;
        public float GlowingIntensity => _glowingIntensity;
        public float ShadowExposureDuration => Mathf.Max(0.1f, _shadowExposureDuration);

        public float LightTransitionSpeed => _lightTransitionSpeed;
    }
}