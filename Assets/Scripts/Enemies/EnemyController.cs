using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] EnemyStatsSO stats;
    [SerializeField] Vector3[] patrolOffsets = new Vector3[]
    {
        new Vector3(-3f, 0f, 0f),
        new Vector3(3f, 0f, 0f),
        new Vector3(0f, 0f, 3f)
    };

    enum State { Patrol, Chase, Flee }

    State currentState = State.Patrol;
    Vector3[] waypoints;
    int waypointIndex;
    Transform playerTarget;
    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        waypoints = new Vector3[patrolOffsets.Length];
        for (int i = 0; i < patrolOffsets.Length; i++)
            waypoints[i] = startPosition + patrolOffsets[i];

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTarget = player.transform;
    }

    void Update()
    {
        if (playerTarget == null) return;

        float distToPlayer = Vector3.Distance(transform.position, playerTarget.position);
        EnemyHealth hp = GetComponent<EnemyHealth>();

        // [CUSTOM_ENEMY_BEHAVIOR] — flee when low health
        if (hp != null && hp.HealthPercent < 0.3f)
            currentState = State.Flee;
        else if (distToPlayer < stats.detectRange)
            currentState = State.Chase;
        else
            currentState = State.Patrol;

        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                break;
            case State.Flee:
                Flee();
                break;
        }
    }

    void Patrol()
    {
        if (waypoints.Length == 0) return;
        Vector3 target = waypoints[waypointIndex];
        target.y = transform.position.y;
        transform.position = Vector3.MoveTowards(transform.position, target, stats.patrolSpeed * Time.deltaTime);
        FaceDirection(target - transform.position);

        if (Vector3.Distance(transform.position, target) < 0.3f)
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
    }

    void Chase()
    {
        Vector3 dir = playerTarget.position - transform.position;
        dir.y = 0f;
        transform.position = Vector3.MoveTowards(transform.position, transform.position + dir.normalized, stats.chaseSpeed * Time.deltaTime);
        FaceDirection(dir);
    }

    void Flee()
    {
        Vector3 dir = transform.position - playerTarget.position;
        dir.y = 0f;
        transform.position = Vector3.MoveTowards(transform.position, transform.position + dir.normalized, stats.patrolSpeed * Time.deltaTime);
        FaceDirection(dir);
    }

    void FaceDirection(Vector3 dir)
    {
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), 8f * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IDamageable player = collision.gameObject.GetComponent<IDamageable>();
            if (player != null)
            {
                Vector3 knockDir = (collision.transform.position - transform.position).normalized;
                knockDir.y = 0.3f;
                player.TakeDamage(stats.damage, knockDir * 5f);
            }
        }
    }
}