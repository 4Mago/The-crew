using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
    [SerializeField] float openHeight = 5f;
    [SerializeField] float openSpeed = 2f;

    bool isOpen;
    Vector3 closedPos;
    Vector3 openPos;

    void Awake()
    {
        closedPos = transform.position;
        openPos = closedPos + Vector3.up * openHeight;
    }

    void OnEnable()
    {
        GameEvents.OnPressurePlateActivated += Open;
    }

    void OnDisable()
    {
        GameEvents.OnPressurePlateActivated -= Open;
    }

    public void Open()
    {
        if (!isOpen)
        {
            isOpen = true;
            StartCoroutine(OpenRoutine());
        }
    }

    IEnumerator OpenRoutine()
    {
        while (Vector3.Distance(transform.position, openPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, openPos, openSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = openPos;
    }
}