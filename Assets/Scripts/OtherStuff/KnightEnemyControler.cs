using UnityEngine;

public class KnightEnemyControler : MonoBehaviour
{       
        [SerializeField] private float _speed;
        [SerializeField] private float _revertTime;
        [SerializeField] private float _hitTime;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Collider2D[] turnCollider;
        [SerializeField] private Collider2D _enemyCollider;

        private const int IDLE = 0;
        private const int WALK = 1;
        private const int REVERT = 2;
        private const int HIT = 3;
        private const int DEAD = 4;

        private float _currentState;
        private float _currentRevertTime;
        private float _timer;

        private void Start()
        {
            _currentState = WALK;
            _currentRevertTime = 0;
            _timer = _hitTime;
        }

        public void EnterHit()
        {
            _currentState = HIT;
            _timer = _hitTime;

            animator.SetTrigger("Hit");
        }

        public void EnterDeath()
        {
            _currentState = DEAD;

            animator.SetTrigger("Death");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_currentState != WALK) return;


            for (int i = 0; i < turnCollider.Length; i++)
            {
                if (other == turnCollider[i])
                {
                    _currentState = IDLE;
                    _currentRevertTime = 0;
                }
            }
        }

        private void FixedUpdate()
        {
            switch (_currentState)
            {
                case IDLE:
                    IdleState();
                    break;

                case WALK:
                    WalkState();
                    break;

                case REVERT:
                    RevertState();
                    break;

                case HIT:
                    HitState();
                    break;

                case DEAD:
                    DeadState();
                    break;

            }
        }

        private void HitState()
        {
            rb.linearVelocity = Vector2.zero;
            _timer -= Time.fixedDeltaTime;
            if (_timer <= 0)
            {
                _currentState = WALK;

                for (int i = 0; i < turnCollider.Length; i++)
                {
                    if (_enemyCollider.IsTouching(turnCollider[i]))
                    {
                        _currentState = IDLE;
                        _currentRevertTime = 0;
                    }
                }
            }
        }

        private void DeadState()
        {
            rb.linearVelocity = Vector2.zero;
            _enemyCollider.enabled = false;
            Destroy(gameObject, 2);
        }

        private void IdleState()
        {
            animator.SetBool("isRunning", false);
            rb.linearVelocity = Vector2.zero;
            _currentRevertTime += Time.fixedDeltaTime;
            if (_currentRevertTime >= _revertTime)
            {
                _currentRevertTime = 0;
                _currentState = REVERT;
            }
        }

        private void WalkState()
        {
            rb.MovePosition(rb.position + Vector2.right * _speed * Time.fixedDeltaTime);
            sprite.flipX = _speed < 0;
            animator.SetBool("isRunning", true);
        }

        private void RevertState()
        {
            _speed *= -1;
            _currentState = WALK;
        }    
}
