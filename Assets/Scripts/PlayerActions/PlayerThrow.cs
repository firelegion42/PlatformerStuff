using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerThrow : ThrowHandler
{
    [SerializeField] private GameObject _suriken;
    [SerializeField] private float _throwSpeed;
    [SerializeField] private Transform _throwPoint;
    [SerializeField] private SpriteRenderer _playerSprite;
    [SerializeField] private PlayerViewDirection _playerView;
    private GameObject currentSuriken;
       
    public override void Throw()
    {
        currentSuriken = Instantiate(_suriken, _throwPoint.position, Quaternion.identity);

        ThrowDirection();
        PlayerCollision();
        DestroySuriken();
    }   

    private void ThrowDirection()
    {
        Rigidbody2D currentVelocity = currentSuriken.GetComponent<Rigidbody2D>();

        float throwDirection = _playerView.CurrentDirection;
        currentVelocity.linearVelocity = new Vector2(throwDirection * _throwSpeed, 0f);

    }

    private void PlayerCollision()
    {
        Physics2D.IgnoreCollision(currentSuriken.GetComponent<Collider2D>(), _playerSprite.GetComponentInChildren<Collider2D>());
    }

    private void DestroySuriken()
    {
        Destroy(currentSuriken, 1);
    }
}
