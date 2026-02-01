using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody rb;

    [Header("Variables")]
    [SerializeField] float rotationSpeed = 10f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rb.freezeRotation = true; // Prevent physics torque from spinning player
    }

    private void FixedUpdate()
    {
        if (rb.isKinematic) return;

        Vector2 moveInput = PlayerController.Instance.moveInput;

        float horizontalInput = moveInput.x;
        float verticalInput = moveInput.y;

        // Calculate movement direction based on player forward/right
        Vector3 inputDir =
            transform.forward * verticalInput +
            transform.right * horizontalInput;

        inputDir.y = 0.0f;

        if (inputDir.sqrMagnitude < 0.0001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(inputDir.normalized, Vector3.up);

        Quaternion newRotation = Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }
}
