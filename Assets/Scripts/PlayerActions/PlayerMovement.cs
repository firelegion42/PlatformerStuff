using UnityEngine;

public class PlayerMovement : MoveHandler
 {
    [SerializeField, Range(0, 10)] private float _speed = 8.0f;
    [SerializeField] private Rigidbody2D _playerRB;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private PlayerViewDirection _playerView;
    [SerializeField] private Transform _legsColliderPos;
    [SerializeField] private bool _isGrounded;
    [SerializeField] private LayerMask _groundMask;
    private Vector2 _direction;
    private bool _isMoving;

    public override void Move(Vector2 direction)
    {
        _direction = direction;
    }

    private void FixedUpdate()
    {
        CharacterMovement();
        MovementDirection();
        AnimatorState();
    }
    private void CharacterMovement()
    {
        Vector2 overlapCirclePos = _legsColliderPos.position;
        _isGrounded = Physics2D.OverlapCircle(overlapCirclePos, 0.2f, _groundMask);
        _animator.SetBool("isGrounded", _isGrounded);

        if (_isGrounded)
        {
            _playerRB.linearVelocity = new Vector2(_direction.x * _speed, _playerRB.linearVelocity.y);
        }
    }

    private void MovementDirection()
    {
        _isMoving = _direction.x != 0;

        if (_isMoving)
        {
            _playerView.PlayerFlip(_direction);
        }
    }

    private void AnimatorState()
    {
        if (_isMoving && _isGrounded)
        {
            _animator.SetBool("isRunning", true);
        }

        else
            _animator.SetBool("isRunning", false);
    }
}

