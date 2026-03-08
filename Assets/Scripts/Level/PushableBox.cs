using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PushableBox : MonoBehaviour, IPushable
{
    [SerializeField] float bounceImpulse = 3f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Push(Vector3 force)
    {
        rb.AddForce(force, ForceMode.Impulse);
        rb.AddForce(Vector3.up * bounceImpulse, ForceMode.Impulse);
    }
}