using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class ThrowState : EnemyHandler
{
    [SerializeField] private float _attackRange;
    [SerializeField] private float _arrowSpeedMultiplier;
    [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private GameObject _arrow;
    [SerializeField] private float _cooldownTime;
    [SerializeField] private Transform _shotPosition;

    private bool _cooldown;
    private Vector2 _shotDirection;
    private GameObject _currentArrow;

    public override float Evaluate()
    {
        Vector2 _shotDirection = new Vector2(_enemy.Speed, 0f);

       // Debug.DrawRay(transform.position, _shotDirection * _attackRange, Color.red);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, _shotDirection, _attackRange, _playerLayer);

        if(hit.collider != null && _cooldown == false)
        {
            return 50f;
        }

        else return 0f;
    }

    public override void Execute()
    {
        _globalControler.Move(new Vector2(_enemy.Speed, 0f));
        _enemy.EnemyAnimator.SetTrigger("Attack");

        if (_cooldown == false)
        {
            StartCoroutine(RangeAttack());
        }
           
    }

    private IEnumerator RangeAttack()
    {

        _cooldown = true;
        _currentArrow = Instantiate(_arrow, _shotPosition.position, Quaternion.identity);

        float arrowVelocity = _enemy.Speed * _arrowSpeedMultiplier;

        Rigidbody2D currentVelocity = _currentArrow.GetComponent<Rigidbody2D>();

        currentVelocity.linearVelocity = new Vector2(arrowVelocity, 0f);

        Destroy(_currentArrow, 2f);

        yield return new WaitForSeconds(_cooldownTime);

        _cooldown = false;
    }
}
