using UnityEngine;

public abstract class ControlHandler : MonoBehaviour
{
    public Vector2 MoveDirection;
    public bool Jump;
    public bool Throw;
   

    public abstract void DecideAction();
}
