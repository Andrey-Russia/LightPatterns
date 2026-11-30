using UnityEngine;
using System;

namespace LightsPattern.Entities.Enemy
{
    public enum EnemyState
    {
        Wander,
        Chase,
        Flee
    }

    public sealed class EnemyStateMachine
    {
        private readonly EnemyBalance _balance;

        private float _fleeTimeRemaining;

        public EnemyState State { get; private set; } = EnemyState.Wander;

        public event Action<EnemyState> StateChanged;

        public EnemyStateMachine(EnemyBalance balance)
        {
            _balance = balance;
        }

        public void Tick(float distanceToPlayer, float detectionRadius, float repelRadius, bool canRepel, float deltaTime)
        {
            _fleeTimeRemaining = Mathf.Max(0f, _fleeTimeRemaining - deltaTime);

            if (canRepel && distanceToPlayer <= repelRadius)
            {
                _fleeTimeRemaining = _balance.MinimumFleeDuration;

                ChangeState(EnemyState.Flee);
                return;
            }

            if (State == EnemyState.Flee)
            {
                bool nearBrightLight = canRepel && distanceToPlayer <= repelRadius + _balance.TransitionMargin;

                if (_fleeTimeRemaining > 0f || nearBrightLight)
                {
                    return;
                }
            }

            float chaseRadius = detectionRadius;

            if (State == EnemyState.Chase)
            {
                chaseRadius += _balance.TransitionMargin;
            }

            ChangeState(distanceToPlayer <= chaseRadius ? EnemyState.Chase : EnemyState.Wander);
        }

        private void ChangeState(EnemyState state)
        {
            if (State == state)
            {
                return;
            }

            State = state;
            StateChanged?.Invoke(State);
        }
    }
}