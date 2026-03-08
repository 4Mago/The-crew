using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    bool activated;
    Vector3 upPos;
    Vector3 downPos;
    [SerializeField] float pressDepth = 0.15f;

    void Start()
    {
        upPos = transform.position;
        downPos = upPos - new Vector3(0f, pressDepth, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (activated) return;
        if (other.CompareTag("Pushable") || other.GetComponent<IPushable>() != null)
        {
            activated = true;
            transform.position = downPos;
            GameEvents.PressurePlateActivated();
        }
    }
}