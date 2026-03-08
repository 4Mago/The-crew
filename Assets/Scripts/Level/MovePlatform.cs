using UnityEngine;

public class MovePlatform : MonoBehaviour
{
    [SerializeField] Vector3 moveDirection = Vector3.right;
    [SerializeField] float moveDistance = 5f;
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float bobAmplitude = 0.2f;
    [SerializeField] float bobFrequency = 1.5f;
    [SerializeField] float rotateSpeed = 10f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        float bob = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        transform.position = startPosition + moveDirection.normalized * offset + Vector3.up * bob;
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(transform);
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(null);
    }
}