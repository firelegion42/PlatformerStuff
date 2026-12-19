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


            if (_currentDirection.x > 0)
            {
                _enemyData.EnemySprite.flipX = true;
            }
            else if (_currentDirection.x < 0)
            {
                _enemyData.EnemySprite.flipX = false;
            }

            _enemyData.EnemyAnimator.SetBool("isRunning", true);
        }
    }
}
