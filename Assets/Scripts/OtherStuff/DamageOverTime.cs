using UnityEngine;
using System.Collections;

public class DamageOverTime : MonoBehaviour
{
    [SerializeField] private float _damageTick;
    [SerializeField] private float _damageInterval;
    [SerializeField] private float _poisonTime;
    [SerializeField] private HealthSlider _slider;
    private Coroutine _activeCoroutine;
    private bool _inZone;
    private float remainingTime;

    private void OnTriggerEnter2D(Collider2D collision)
    {
      HitPoints hp = collision.GetComponentInParent<HitPoints>();            
        {
            _inZone = true;

            if(_activeCoroutine == null)
            {
                _slider.ChangeColor();
                _activeCoroutine = StartCoroutine(DealDot(hp));
            }            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
       _inZone = false;
    }

    private IEnumerator DealDot(HitPoints _hitPoints)
    {
        remainingTime = _poisonTime;

        while(_hitPoints != null && _hitPoints.isAlive)
        {
            _hitPoints.TakeDamage(_damageTick);

            yield return new WaitForSeconds(_damageInterval);

            if(_inZone)
            {
                remainingTime = _poisonTime;
            }

            else
            {
                remainingTime -= _damageInterval;

                if(remainingTime < 0)
                {
                    break;
                }
            }
        }
        _slider.ChangeColorBack();
        _activeCoroutine = null;
    }   
}
