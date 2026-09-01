using UnityEngine;

public class PlayerControl : ControlHandler
{
    [SerializeField] private GlobalControler _globalControler;

    private const string _horizontalAxis = "Horizontal";
    private const string _verticalAxis = "Vertical";
    private const string _jumpButton = "Jump";
    private const string _throwButton = "Fire1";


    public override void DecideAction()
    {
       MoveDirection = new Vector2(Input.GetAxis(_horizontalAxis), Input.GetAxis(_verticalAxis)).normalized;
        _globalControler.Move(MoveDirection);

        Jump = Input.GetButtonDown(_jumpButton);
        if (Jump)
        {
            _globalControler.Jump(MoveDirection);
        }

        Throw = Input.GetButtonDown(_throwButton);
        if (Throw)
        {
            _globalControler.Throw();
        }
    }
}
