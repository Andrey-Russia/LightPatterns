using LightsPattern.Core;
using LightsPattern.Entities.Player;
using UnityEngine;
using LightsPattern.Systems;

namespace LightsPattern.Entities.Enemy
{
    public sealed class EnemyAI : MonoBehaviour
    {
        [SerializeField] private EnemyBalance _balance;
        [SerializeField] private GameManager _gameManager;

        [SerializeField] private PlayerLightController _playerLight;
        [SerializeField] private PlayerStateMachine _playerStateMachine;

        [SerializeField] private RoomBounds _roomBounds;
        [SerializeField] private Collider2D _bodyCollider;
        [SerializeField] private Rigidbody2D _rb;
        private Rigidbody2D _rigidbody;
        private EnemyStateMachine _stateMachine;

        private Vector2 _wanderTarget;
        private Vector2 _lastDirection = Vector2.right;
        private float _wanderTimeRemaining;

        public EnemyState State => _stateMachine == null ? EnemyState.Wander : _stateMachine.State;

        private void Awake()
        {
            _rigidbody = _rb;

            _stateMachine = new EnemyStateMachine(_balance);

            ChooseWanderTarget();
        }

        private void FixedUpdate()
        {
            if (!_gameManager.IsPlaying || _playerStateMachine.IsDying)
            {
                return;
            }

            Vector2 playerPosition = _playerStateMachine.transform.position;

            Vector2 toPlayer = playerPosition - _rigidbody.position;

            float detectionRadius = Mathf.Lerp(_balance.MinimumDetectionRadius, _balance.MaximumDetectionRadius, _playerLight.NormalizedBrightness);

            bool canRepel = _playerLight.Charge > 0f && _playerLight.CurrentLightIntensity >= _balance.RepelIntensityThreshold;

            _stateMachine.Tick(toPlayer.magnitude, detectionRadius, _playerLight.CurrentLightRadius, canRepel, Time.fixedDeltaTime);

            Vector2 direction;
            float speed;

            switch (_stateMachine.State)
            {
                case EnemyState.Chase:
                    direction = toPlayer.normalized;
                    speed = _balance.ChaseSpeed;
                    break;

                case EnemyState.Flee:
                    direction = toPlayer.sqrMagnitude > 0.0001f ? -toPlayer.normalized : _lastDirection;

                    speed = _balance.FleeSpeed;
                    break;

                default:
                    direction = GetWanderDirection();
                    speed = _balance.WanderSpeed;
                    break;
            }

            Move(direction, speed);
        }

        private Vector2 GetWanderDirection()
        {
            _wanderTimeRemaining -= Time.fixedDeltaTime;

            if (_wanderTimeRemaining <= 0f || Vector2.Distance(_rigidbody.position, _wanderTarget) < 0.2f)
            {
                ChooseWanderTarget();
            }

            return (_wanderTarget - _rigidbody.position).normalized;
        }

        private void ChooseWanderTarget()
        {
            Vector2 halfSize = _bodyCollider.bounds.extents;

            _wanderTarget = _roomBounds.GetRandomPosition(halfSize);
            _wanderTimeRemaining = _balance.WanderTargetInterval;
        }

        private void Move(Vector2 direction, float speed)
        {
            if (direction.sqrMagnitude > 0.0001f)
            {
                _lastDirection = direction;
            }

            Vector2 nextPosition = _rigidbody.position + direction * speed * Time.fixedDeltaTime;

            Vector2 halfSize = _bodyCollider.bounds.extents;

            nextPosition = _roomBounds.ConstrainPosition(nextPosition, halfSize);

            _rigidbody.MovePosition(nextPosition);
        }
    }
}