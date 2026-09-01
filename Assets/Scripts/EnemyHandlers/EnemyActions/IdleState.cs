using UnityEngine;
using UnityEngine.UIElements;

public class IdleState : EnemyHandler
{
    public override float Evaluate()
    {
        if (_enemy.NearWall)
        {
            return 10f;
        }

        else
        {
            return 0f;
        }
    }

    public override void Execute()
    {
        _enemy.EnemyAnimator.SetBool("isRunning", false);
       
        _enemyBrain.MoveDirection = Vector2.zero;

        _enemy.RevertTime += Time.fixedDeltaTime;
        if (_enemy.RevertTime >= _enemy.RevertWaitTime)
        {
            Debug.Log("Flip");
            _enemy.FlipDirection();
        }
    }
}
