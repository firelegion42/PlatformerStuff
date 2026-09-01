using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.TextCore.Text;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private Animator _playerAnimator;
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private Rigidbody2D _playerRB;


    public void Death()
    {
        _playerAnimator.SetTrigger("Death");
        DeleteSprite();

        if (_playerMovement != null)
            _playerMovement.enabled = false;
        _playerRB.linearVelocity = Vector2.zero;
        _playerRB.bodyType = RigidbodyType2D.Kinematic;
        

        DeleteSprite();
    }

    private void DeleteSprite()
    {
        Destroy(gameObject, 2);
    }
}
