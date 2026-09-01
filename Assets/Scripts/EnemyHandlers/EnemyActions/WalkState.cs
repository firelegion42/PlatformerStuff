using UnityEngine;

public class WalkState : EnemyHandler
{
    
    public override float Evaluate()
    {
        return 1f;
    }

    public override void Execute()
    {
        var MoveDirection = new Vector2(_enemy.Speed, 0f);
        _globalControler.Move(MoveDirection);
    }
}
