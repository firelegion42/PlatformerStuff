    using UnityEngine;
    using UnityEngine.Events;

public class HitPoints : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private Animator _playerAnimator;
    [SerializeField] public UnityEvent<float> healthChanged;
    [SerializeField] private UnityEvent dead;
    
    private float _currentHealth;
    public bool isAlive => _currentHealth > 0;

    public float MaxHealth => _maxHealth;
    public float CurrentHealth => _currentHealth;
    
    private void Awake()
    {    
        
        _currentHealth = _maxHealth;
         
    }

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;  

        Debug.Log($"Hit: {_currentHealth}");
        _playerAnimator.SetTrigger("Hit");
        healthChanged.Invoke(_currentHealth);
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            dead.Invoke();
        }
    }  
}
