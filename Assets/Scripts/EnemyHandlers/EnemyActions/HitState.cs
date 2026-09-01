using UnityEngine;

public class HitState : EnemyHandler

{
    public override float Evaluate()
    {
        if (_enemy.IsHit)
        {
            return 30f;
        }

        else
        {
            return 0f;
        }
    }
    
    public override void Execute()
    {
        _enemyBrain.MoveDirection = Vector2.zero;
        _enemy.HitTimer -= Time.fixedDeltaTime;
        if (_enemy.HitTimer <= 0)
        {
            _enemy.IsHit = false;

            for (int i = 0; i < _enemy.TurnEnemyCollider.Length; i++)
            {
                if (_enemy.EnemyCollider.IsTouching(_enemy.TurnEnemyCollider[i]))
                {
                    _enemy.NearWall = true;
                    _enemy.RevertTime = 0;
                }
            }
        }
    }
}
