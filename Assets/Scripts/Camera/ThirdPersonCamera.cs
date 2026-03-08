using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 3f, -7f);
    [SerializeField] float followSpeed = 5f;
    [SerializeField] float rotationSpeed = 3f;
    [SerializeField] float mouseSensitivity = 2f;
    [SerializeField] float minPitch = -20f;
    [SerializeField] float maxPitch = 60f;

    [Header("Combo Zoom")]
    [SerializeField] float normalFOV = 60f;
    [SerializeField] float comboFOV = 70f;
    [SerializeField] float fovLerpSpeed = 2f;

    float yaw;
    float pitch = 10f;
    float targetFOV;
    Camera cam;
    float comboZoomTimer;

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        targetFOV = normalFOV;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable()
    {
        GameEvents.OnComboChanged += HandleCombo;
    }

    void OnDisable()
    {
        GameEvents.OnComboChanged -= HandleCombo;
    }

    void HandleCombo(int combo)
    {
        if (combo >= 3)
        {
            targetFOV = comboFOV;
            comboZoomTimer = 2f;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yaw += mouseX;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1.5f);

        if (comboZoomTimer > 0f)
        {
            comboZoomTimer -= Time.deltaTime;
            if (comboZoomTimer <= 0f)
                targetFOV = normalFOV;
        }

        if (cam != null)
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, fovLerpSpeed * Time.deltaTime);
    }
}