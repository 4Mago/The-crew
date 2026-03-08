using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "TheCrew/EnemyStats")]
public class EnemyStatsSO : ScriptableObject
{
    [Header("Health")]
    public float health = 75f;
    public float staggerThreshold = 25f;
    public float damage = 20f;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float detectRange = 10f;

    [Header("Stagger")]
    public float staggerForce = 5f;
    public float staggerInvulnDuration = 1f;
    public float staggerWobbleIntensity = 15f;
}