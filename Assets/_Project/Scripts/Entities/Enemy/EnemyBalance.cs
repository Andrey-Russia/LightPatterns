using UnityEngine;

namespace LightsPattern.Entities.Enemy
{
    [CreateAssetMenu(fileName = "EnemyBalance", menuName = "Light Patterns/Balance/Enemy")]
    public sealed class EnemyBalance : ScriptableObject
    {
        [Header("Передвижение")]
        [SerializeField] private float _wanderSpeed = 1.2f;
        [SerializeField] private float _chaseSpeed = 2.8f;
        [SerializeField] private float _fleeSpeed = 3.8f;
        [SerializeField] private float _wanderTargetInterval = 3f;

        [Header("Поиск")]
        [SerializeField] private float _minimumDetectionRadius = 1.5f;
        [SerializeField] private float _maximumDetectionRadius = 9f;

        [Header("Fear")]
        [SerializeField] private float _repelIntensityThreshold = 0.75f;
        [SerializeField] private float _minimumFleeDuration = 0.8f;
        [SerializeField] private float _transitionMargin = 0.7f;


        public float WanderSpeed => _wanderSpeed;
        public float ChaseSpeed => _chaseSpeed;
        public float FleeSpeed => _fleeSpeed;

        public float WanderTargetInterval => Mathf.Max(0.1f, _wanderTargetInterval);

        public float MinimumDetectionRadius => _minimumDetectionRadius;

        public float MaximumDetectionRadius => Mathf.Max(_minimumDetectionRadius, _maximumDetectionRadius);

        public float RepelIntensityThreshold => _repelIntensityThreshold;

        public float MinimumFleeDuration => _minimumFleeDuration;

        public float TransitionMargin => _transitionMargin;
    }
}