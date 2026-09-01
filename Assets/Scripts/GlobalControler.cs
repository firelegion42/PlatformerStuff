using JetBrains.Annotations;
using UnityEngine;

public class GlobalControler : MonoBehaviour
{
    [SerializeField] private ControlHandler _entityControl;
    private MoveHandler _movement;
    private JumpHandler _jump;
    private ThrowHandler _throw;

    private void Awake()
    {
        TryGetComponent(out _movement);
        TryGetComponent(out _jump);
        TryGetComponent(out _throw);
    }

    private void Update()
    {
        _entityControl.DecideAction();

    }
    public void Move(Vector2 direction)
    {
        _movement.Move(direction);
    }
    public void Jump(Vector2 direction)
    {
        _jump.Jump(direction);
    }

    public void Throw()
    {
        _throw.Throw();
    }

}