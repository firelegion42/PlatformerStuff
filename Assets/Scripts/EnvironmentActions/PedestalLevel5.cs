using UnityEngine;
using UnityEngine.Events;

public class PedestalLevel5 : MonoBehaviour
{
    [SerializeField] private PlayerMovement _player;
    [SerializeField] private GameObject _createdBonus;
    [SerializeField] private UnityEvent _lastBonus;

    private bool _gaveBonus;
       
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<PlayerMovement>() != null && _gaveBonus == false)
        {
           GameObject _bonus = Instantiate(_createdBonus, transform.position, Quaternion.identity);
            _gaveBonus = true;

            Animator _animator = _bonus.GetComponentInChildren<Animator>();
            if(_animator != null)
            {
                _animator.SetTrigger("Bonus");
            }            

            _lastBonus.Invoke();
            Destroy(_bonus, 2);
        }
    }
}
