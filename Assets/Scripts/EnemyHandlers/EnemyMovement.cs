using UnityEngine;

public class EnemyMovement : MoveHandler
{
   [SerializeField] private EnemyData _enemyData;

    private Vector2 _currentDirection;

    public override void Move(Vector2 direction)
    {
        _currentDirection = direction;
    }

    private void Update()
    {
        if (!_enemyData.IsDead)
        {
            Vector2 movement = _currentDirection * Time.deltaTime;
            _enemyData.RB.MovePosition(_enemyData.RB.position + movement);

            _enemyData.EnemySprite.flipX = _enemyData.Speed < 0;
            _enemyData.EnemyAnimator.SetBool("isRunning", true);
        }
    }
}
