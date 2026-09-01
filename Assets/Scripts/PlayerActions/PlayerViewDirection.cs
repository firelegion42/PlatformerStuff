using UnityEngine;

public class PlayerViewDirection : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _playerSprite;
    private float _direction;
    private float _currentDirection;
    public float CurrentDirection => _currentDirection;

    public void PlayerFlip(Vector2 _direction)
    {        
        _playerSprite.flipX = _direction.x < 0;

        if (_playerSprite.flipX)
            _currentDirection = -1f;

        else
            _currentDirection = 1f;
    }
}
