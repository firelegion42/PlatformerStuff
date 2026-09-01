using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [SerializeField] private PlayerMovement _player;
    [SerializeField] private Animator _animator;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<PlayerMovement>())
        {
            StartFall();
        }
    }

    public void StartFall()
    {
        _animator.SetTrigger("Fall");
        Destroy(gameObject, 3);
    }
}
