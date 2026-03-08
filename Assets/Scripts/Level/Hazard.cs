using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] float damage = 25f;
    [SerializeField] float knockbackForce = 8f;

    void OnTriggerEnter(Collider other)
    {
        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable != null)
        {
            Vector3 knockDir = (other.transform.position - transform.position).normalized;
            knockDir.y = 0.5f;
            knockDir.Normalize();
            damageable.TakeDamage(damage, knockDir * knockbackForce);
        }
    }
}