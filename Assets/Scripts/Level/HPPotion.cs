using UnityEngine;

public class HPPotion : MonoBehaviour, ICollectible
{
    [SerializeField] float healAmount = 25f;
    [SerializeField] float speedBoostMultiplier = 1.4f;
    [SerializeField] float speedBoostDuration = 1f;
    [SerializeField] float bobSpeed = 2f;
    [SerializeField] float bobHeight = 0.3f;
    [SerializeField] float spinSpeed = 90f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPos + Vector3.up * bob;
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Collect(other.gameObject);
    }

    public void Collect(GameObject collector)
    {
        PlayerHealth health = collector.GetComponent<PlayerHealth>();
        if (health != null)
            health.Heal(healAmount);

        PlayerController controller = collector.GetComponent<PlayerController>();
        if (controller != null)
            controller.ApplySpeedBoost(speedBoostMultiplier, speedBoostDuration);

        GameEvents.CollectiblePicked();
        Destroy(gameObject);
    }
}