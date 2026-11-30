using LightsPattern;
using UnityEngine;
using UnityEngine.InputSystem;
using LightsPattern.Systems;

namespace LightsPattern.Entities.Player
{
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerBalance _balance;
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private PlayerStateMachine _stateMachine;
        [SerializeField] private Rigidbody2D _rb;
        [SerializeField] private RoomBounds _roomBounds;
        [SerializeField] private Collider2D _bodyCollider;

        private Rigidbody2D _rigidbody;
        private Vector2 _movementInput;

        public bool IsMoving => _stateMachine != null && _stateMachine.CanControl && _movementInput.sqrMagnitude > 0f;

        private void Awake()
        {
            _rigidbody = _rb;
        }

        private void Update()
        {
            _movementInput = Vector2.zero;


            if (!_stateMachine.CanControl || !Application.isFocused)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;

            float horizontal = 0f;
            float vertical = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                horizontal -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                horizontal += 1f;
            }

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            {
                vertical -= 1f;
            }

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            {
                vertical += 1f;
            }

            _movementInput = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        }

        private void FixedUpdate()
        {
            if (!_stateMachine.CanControl)
            {
                return;
            }

            Vector2 displacement = _movementInput * _balance.MovementSpeed * Time.fixedDeltaTime;

            Vector2 halfSize = _bodyCollider.bounds.extents;

            Vector2 nextPosition = _roomBounds.ConstrainPosition(_rigidbody.position + displacement, halfSize);

            _rigidbody.MovePosition(nextPosition);
        }


        private void OnDisable()
        {
            _movementInput = Vector2.zero;
        }
    }
}