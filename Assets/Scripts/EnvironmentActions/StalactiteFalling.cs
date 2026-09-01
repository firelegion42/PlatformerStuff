using UnityEngine;

public class StalactiteFalling: MonoBehaviour
{
    [SerializeField] private PlayerMovement _player;
    [SerializeField] private Animator _animator;
    [SerializeField] private GameObject _stalactite;
    [SerializeField] private Transform _fallPoint;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<PlayerMovement>())
        {
            _animator.SetTrigger("Fall");            
        }
    }

    public void StalactiteCreation()
    {
        GameObject fallingStalactite = Instantiate(_stalactite, _fallPoint.position, Quaternion.identity);
        Destroy(gameObject);
        Destroy(fallingStalactite, 3);
    }
 }
