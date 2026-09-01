using UnityEngine;

public class DamageDealing : MonoBehaviour
{
    [SerializeField] private float _damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HitPoints hp = collision.GetComponentInParent<HitPoints>();
        if(hp != null)
        hp.TakeDamage(_damage);
    }
}
