using UnityEngine;

public class PlayerJump : JumpHandler
{
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _jumpOffset;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] private bool _isGrounded;
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _legsColliderPos;
    [SerializeField] private LayerMask _groundMask;
    

    private void FixedUpdate()
    {
        Vector2 overlapCirclePos = _legsColliderPos.position;
        _isGrounded = Physics2D.OverlapCircle(overlapCirclePos, _jumpOffset, _groundMask);
    }

    public override void Jump(Vector2 direction)
    {
        if(_isGrounded)
            rb.linearVelocity = new Vector2(direction.x, _jumpForce);
        _animator.SetBool("isRunning", false);
        _animator.SetTrigger("Jump");
        
    }
}
