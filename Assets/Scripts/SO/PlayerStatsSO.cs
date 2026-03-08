using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "TheCrew/PlayerStats")]
public class PlayerStatsSO : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpHeight = 3f;
    public float gravity = -20f;
    public float pushForce = 10f;

    [Header("Combat")]
    public float attackDamage = 25f;
    public float comboWindow = 0.5f;
    public float swingDuration = 0.35f;
    public float comboBonusSpeed = 1.5f;
    public float comboSpeedBoostDuration = 2f;
    public float attackRadius = 1.5f;
    public float attackKnockback = 8f;
    public float comboKnockbackMultiplier = 2f;

    [Header("Health")]
    public float maxHealth = 100f;
}