using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    [Header("Regular Movement")]
    [SerializeField] private float regularLeanForce = 5f;          // How hard you "lean"
    [SerializeField] private float regularMaxSpeed = 5f;           // Terminal velocity
    [SerializeField] private float regularFriction = 1f;            // Natural slowing
    [SerializeField] private float regularReverseResistance = 0.5f; // How hard it is to reverse

    [Header("Carry Movement")]
    [SerializeField] private float carryLeanForce = 2f;          // How hard you "lean"
    [SerializeField] private float carryMaxSpeed = 8f;           // Terminal velocity
    [SerializeField] private float carryFriction = 0.3f;            // Natural slowing
    [SerializeField] private float carryReverseResistance = 0.5f; // How hard it is to reverse

    [Header("Lean Values")]
    [SerializeField] private float graceTimeBeforeDrop;
    [SerializeField] private float carryMomentumThreshold;
    private float carryMomentum;
    public float CarryMomentum => carryMomentum;
    private float timeUntilDrop;

    private float leanForce;
    private float maxSpeed;
    private float friction;
    private float reverseResistance;

    [Header("References")]
    [SerializeField] private Transform orientation;
    [SerializeField] private PickUpController pickUpController;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform cameraTransform;

    private bool isCarrying = false;

    private void Awake()
    {
        rb.freezeRotation = true;
    }

    private void Start()
    {
        OnToggleMovement();
    }

    private void OnEnable()
    {
        PlayerController.OnToggleMovement += OnToggleMovement;

        if (pickUpController != null)
        {
            pickUpController.OnPickup += OnPickupItem;
            pickUpController.OnDrop += OnDropItem;
        }

        rb.isKinematic = false;
    }

    private void OnDisable()
    {
        PlayerController.OnToggleMovement -= OnToggleMovement;

        if (pickUpController != null)
        {
            pickUpController.OnPickup -= OnPickupItem;
            pickUpController.OnDrop -= OnDropItem;
        }

        rb.isKinematic = true;
    }

    private void OnToggleMovement()
    {
        isCarrying = !isCarrying;

        if (isCarrying)
            OnPickupItem();
        else
            OnDropItem();
    }

    public void OnPickupItem()
    {
        leanForce = carryLeanForce;
        maxSpeed = carryMaxSpeed;
        friction = carryFriction;
        reverseResistance = carryReverseResistance;
    }

    public void OnDropItem()
    {
        leanForce = regularLeanForce;
        maxSpeed = regularMaxSpeed;
        friction = regularFriction;
        reverseResistance = regularReverseResistance;
    }

    private void FixedUpdate()
    {
        MoveWithInertia();
    }

    private void MoveWithInertia()
    {
        Vector2 input = PlayerController.Instance.moveInput;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0.0f;
        right.y = 0.0f;

        forward.Normalize();
        right.Normalize();

        Vector3 velocity = rb.linearVelocity;

        Vector3 leanDir = (forward * input.y + right * input.x);

        if (leanDir.sqrMagnitude > 0.001f)
        {
            // Are we leaning against current momentum?
            float dot = Vector3.Dot(velocity.normalized, leanDir);
            float resistance = dot < 0f ? reverseResistance : 1f;

            rb.AddForce(leanDir * leanForce * resistance, ForceMode.Acceleration);
        }
        else
        {
            // Apply friction when not leaning
            rb.AddForce(-velocity * friction, ForceMode.Acceleration);
        }

        // Clamp speed
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        // Clamp horizontal speed only (important!)
        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (horizontalVel.magnitude > maxSpeed)
        {
            horizontalVel = horizontalVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(horizontalVel.x, rb.linearVelocity.y, horizontalVel.z);
        }
    }

    private void Update()
    {
        UpdateLean();
    }

    private void UpdateLean()
    {
        if (pickUpController == null) return;

        if (!pickUpController.isHolding)
        {
            carryMomentum = 0.0f;
            timeUntilDrop = 0.0f;
            return;
        }

        float speed = rb.linearVelocity.magnitude;

        carryMomentum = speed / maxSpeed;

        if (carryMomentum >= carryMomentumThreshold)
        {
            timeUntilDrop += Time.deltaTime;

            if (timeUntilDrop >= graceTimeBeforeDrop)
            {
                pickUpController.DropObject();
            }
        }
    }
}
