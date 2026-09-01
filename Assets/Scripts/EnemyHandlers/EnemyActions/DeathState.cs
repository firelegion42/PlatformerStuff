using UnityEngine;

public class DeathState : EnemyHandler
{
   
    public override float Evaluate()
    {
       if (_enemy.IsDead)
        {
            return 100f;
        }

        else
        {
            return 0f;
        }
    }

    public override void Execute()
    {
        _enemyBrain.MoveDirection = Vector2.zero;
        _enemy.EnemyAnimator.SetTrigger("Death");
    }
}
