using UnityEngine;
using UnityEngine.Events;

public class Bonus : MonoBehaviour
{
    [SerializeField] private GameObject _bonus;
    [SerializeField] private PlayerMovement _player;
    [SerializeField] private FinishLevel _finishLevel;
    [SerializeField] private Animator _animator;
    [SerializeField] public UnityEvent bonusEvent;
    [SerializeField] private Collider2D _collider;

    private bool _isCollected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_isCollected && collision.GetComponentInParent<PlayerMovement>())
        {

            _isCollected = true;
            Debug.Log("BonusCount");
            _animator.SetTrigger("Bonus");
                

            _collider.enabled = false;
            Destroy(gameObject, 2);

            bonusEvent.Invoke();
        }
    }
}
