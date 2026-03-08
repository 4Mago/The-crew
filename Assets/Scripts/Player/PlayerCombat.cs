using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    public enum ComboState { Idle, Swing1, Swing2, Swing3 }

    [SerializeField] PlayerStatsSO stats;
    [SerializeField] PlayerInputWrapper input;
    [SerializeField] Transform batTip;
    [SerializeField] Animator animator;
    [SerializeField] LayerMask hitLayers = ~0;

    ComboState currentState = ComboState.Idle;
    float swingTimer;
    float comboTimer;
    bool bufferedAttack;
    int comboCount;

    PlayerController playerController;

    void Awake()
    {
        if (input == null) input = GetComponent<PlayerInputWrapper>();
        playerController = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (input.AttackPressed)
            bufferedAttack = true;

        switch (currentState)
        {
            case ComboState.Idle:
                if (bufferedAttack)
                {
                    bufferedAttack = false;
                    EnterSwing(ComboState.Swing1);
                }
                break;

            case ComboState.Swing1:
            case ComboState.Swing2:
            case ComboState.Swing3:
                swingTimer -= Time.deltaTime;
                if (swingTimer <= 0f)
                {
                    if (bufferedAttack && currentState != ComboState.Swing3)
                    {
                        bufferedAttack = false;
                        ComboState next = currentState + 1;
                        EnterSwing(next);
                    }
                    else
                    {
                        comboTimer -= Time.deltaTime;
                        if (comboTimer <= 0f || currentState == ComboState.Swing3)
                            ResetCombo();
                        else if (bufferedAttack && currentState == ComboState.Swing3)
                        {
                            bufferedAttack = false;
                            ResetCombo();
                        }
                    }
                }
                break;
        }
    }

    void EnterSwing(ComboState state)
    {
        currentState = state;
        swingTimer = stats.swingDuration;
        comboTimer = stats.comboWindow;
        comboCount = (int)state;

        GameEvents.ComboChanged(comboCount);

        if (animator != null)
            animator.SetTrigger(state.ToString());

        PerformHit(state);
    }

    void PerformHit(ComboState state)
    {
        Vector3 center = batTip != null ? batTip.position : transform.position + transform.forward * 1f;
        Collider[] hits = Physics.OverlapSphere(center, stats.attackRadius, hitLayers);

        float knockbackForce = stats.attackKnockback;
        float damage = stats.attackDamage;

        if (state == ComboState.Swing3)
        {
            knockbackForce *= stats.comboKnockbackMultiplier;
            if (playerController != null)
                playerController.ApplySpeedBoost(stats.comboBonusSpeed, stats.comboSpeedBoostDuration);
        }

        foreach (Collider col in hits)
        {
            if (col.gameObject == gameObject) continue;

            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable != null)
            {
                Vector3 knockDir = (col.transform.position - transform.position).normalized;
                knockDir.y = 0.3f;
                knockDir.Normalize();
                damageable.TakeDamage(damage, knockDir * knockbackForce);
            }

            IPushable pushable = col.GetComponent<IPushable>();
            if (pushable != null)
            {
                Vector3 pushDir = (col.transform.position - transform.position).normalized;
                pushable.Push(pushDir * knockbackForce);
            }
        }
    }

    void ResetCombo()
    {
        currentState = ComboState.Idle;
        comboCount = 0;
        bufferedAttack = false;
        GameEvents.ComboChanged(0);
    }
}