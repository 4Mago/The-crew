using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerStatsSO stats;
    [SerializeField] PlayerInputWrapper input;
    [SerializeField] Transform cameraTransform;

    CharacterController cc;
    Vector3 velocity;
    bool isGrounded;
    float currentSpeedMultiplier = 1f;

    public bool IsGrounded => isGrounded;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (input == null) input = GetComponent<PlayerInputWrapper>();
    }

    void Start()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        isGrounded = cc.isGrounded;
        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        Vector2 moveInput = input.Move;
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = forward * moveInput.y + right * moveInput.x;
        float speed = stats.moveSpeed * currentSpeedMultiplier;
        cc.Move(moveDir * speed * Time.deltaTime);

        if (moveDir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir), 10f * Time.deltaTime);

        if (input.JumpPressed && isGrounded)
        {
            float jumpVelocity = Mathf.Sqrt(stats.jumpHeight * -2f * stats.gravity);
            velocity.y = jumpVelocity;
        }

        velocity.y += stats.gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);

        if (input.InteractPressed)
            TryInteract();
    }

    void TryInteract()
    {
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, transform.forward, out RaycastHit hit, 2f))
        {
            IPushable pushable = hit.collider.GetComponent<IPushable>();
            if (pushable != null)
            {
                pushable.Push(transform.forward * stats.pushForce);
            }
        }
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        StartCoroutine(SpeedBoostRoutine(multiplier, duration));
    }

    IEnumerator SpeedBoostRoutine(float multiplier, float duration)
    {
        currentSpeedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        currentSpeedMultiplier = 1f;
    }

}