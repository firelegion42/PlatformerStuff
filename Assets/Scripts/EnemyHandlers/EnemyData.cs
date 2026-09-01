using UnityEngine;

public class EnemyData : MonoBehaviour
{

    [Header("Values")]
    [SerializeField] private float _speed;
    public float Speed => _speed;
    [SerializeField] private float _revertTime;
    public float RevertWaitTime => _revertTime;
    [SerializeField] private float _hitTime;
    public float HitTime => _hitTime;

    [Header("Components")]
    [SerializeField] private Rigidbody2D rb;
    public Rigidbody2D RB => rb;
    [SerializeField] private Animator animator;
    public Animator EnemyAnimator => animator;
    [SerializeField] private SpriteRenderer sprite;
    public SpriteRenderer EnemySprite => sprite;

    [SerializeField] private Collider2D[] turnCollider;
    public Collider2D[] TurnEnemyCollider => turnCollider;
    [SerializeField] private Collider2D _enemyCollider;

    public Collider2D EnemyCollider => _enemyCollider;

    private bool _isDead;
    private bool _isHit;
    private bool _nearWall;
    private float hitTimer;
    private float revertTime;
    public bool IsDead { get => _isDead; set => _isDead = value; }
    public bool IsHit { get => _isHit; set => _isHit = value; }
    public bool NearWall { get => _nearWall; set => _nearWall = value; }
    public float HitTimer { get => hitTimer; set => hitTimer = value; }
    public float RevertTime { get => revertTime; set => revertTime = value; }
        

    public void EnterHit()
    {
        IsHit = true;
        HitTimer = _hitTime;

        animator.SetTrigger("Hit");
    }

    public void EnterDeath()
    {
        IsDead = true;     
        _enemyCollider.enabled = false;
        //animator.SetTrigger("Death");
        //animator.SetBool("isRunning", false);
        Destroy(gameObject, 3);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        for (int i = 0; i < turnCollider.Length; i++)
        {
            if (collision == turnCollider[i])
            {
                NearWall = true;
                RevertTime = 0;
                return;
            }
        }       
    }

    public void FlipDirection()
    {
        _speed *= -1;
        NearWall = false;
    }
}
