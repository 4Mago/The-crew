using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] EnemyStatsSO stats;
    [SerializeField] GameObject potionPrefab;

    float currentHealth;
    bool isInvulnerable;
    bool isDead;

    public float HealthPercent => stats.health > 0 ? currentHealth / stats.health : 0f;

    void Awake()
    {
        currentHealth = stats.health;
    }

    public void TakeDamage(float amount, Vector3 knockback)
    {
        if (isDead || isInvulnerable) return;

        currentHealth -= amount;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(knockback * stats.staggerForce, ForceMode.Impulse);

        if (currentHealth <= 0f)
        {
            Die();
            return;
        }

        StartCoroutine(StaggerRoutine());
    }

    IEnumerator StaggerRoutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;
        Quaternion originalRot = transform.rotation;

        while (elapsed < stats.staggerInvulnDuration)
        {
            float wobble = Mathf.Sin(elapsed * 30f) * stats.staggerWobbleIntensity;
            transform.rotation = originalRot * Quaternion.Euler(0f, 0f, wobble);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = originalRot;
        isInvulnerable = false;
    }

    void Die()
    {
        isDead = true;
        GameEvents.EnemyDied(gameObject);

        if (potionPrefab != null && Random.value < 0.5f)
            Instantiate(potionPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);

        Destroy(gameObject, 0.1f);
    }
}