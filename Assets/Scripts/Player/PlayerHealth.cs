using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] PlayerStatsSO stats;

    float currentHealth;
    Vector3 respawnPoint;
    bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => stats.maxHealth;

    void Awake()
    {
        currentHealth = stats.maxHealth;
        respawnPoint = transform.position;
    }

    void Start()
    {
        GameEvents.HealthChanged(currentHealth, stats.maxHealth);
    }

    public void TakeDamage(float amount, Vector3 knockback)
    {
        if (isDead) return;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        GameEvents.HealthChanged(currentHealth, stats.maxHealth);

        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null)
            cc.Move(knockback * 0.3f);

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(stats.maxHealth, currentHealth + amount);
        GameEvents.HealthChanged(currentHealth, stats.maxHealth);
    }

    void Die()
    {
        isDead = true;
        GameManager.Instance?.RespawnPlayer();
    }

    public void Respawn()
    {
        isDead = false;
        currentHealth = stats.maxHealth;
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        transform.position = respawnPoint;
        if (cc != null) cc.enabled = true;
        GameEvents.HealthChanged(currentHealth, stats.maxHealth);
    }

    public void SetCheckpoint(Vector3 pos) => respawnPoint = pos;
}