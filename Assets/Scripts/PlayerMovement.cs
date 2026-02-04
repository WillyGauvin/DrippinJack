using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public enum BaseMovementState
    {
        Regular,
        Carry
    }
    public enum SurfaceState
    {
        Normal,
        Sweat
    }

    private BaseMovementState baseState = BaseMovementState.Regular;
    private SurfaceState surfaceState = SurfaceState.Normal;
    public SurfaceState AnimSurfaceState => surfaceState;


    [Header("Regular Movement")]
    [SerializeField] private float regularLeanForce = 5f;          // How hard you "lean"
    [SerializeField] private float regularMaxSpeed = 5f;           // Terminal velocity
    [SerializeField] private float regularFriction = 2f;            // Natural slowing
    [SerializeField] private float regularReverseResistance = 1f; // How hard it is to reverse

    [Header("Carry Movement")]
    [SerializeField] private float carryLeanForce = 2f;
    [SerializeField] private float carryMaxSpeed = 8f;
    [SerializeField] private float carryFriction = 1f;
    [SerializeField] private float carryReverseResistance = 2f;

    [Header("Sweat Puddle Movement")]
    [SerializeField] private float sweatLeanForce = 0.5f;
    [SerializeField] private float sweatMaxSpeed = 8f;
    [SerializeField] private float sweatFriction = 0.0f;
    [SerializeField] private float sweatReverseResistance = 0.0f;

    [Header("Slope Movement")]
    [SerializeField] private float walkableSlope = 45.0f;
    [SerializeField] private float maxSlopeSpeedMultiplier = 0.1f;
    [SerializeField] private float slideSlop = 35.0f;
    [SerializeField] private float fallSpeedThreshold = 4.5f;
    [SerializeField] private LayerMask groundMask;
    private bool isGrounded;
    private Vector3 groundNormal = Vector3.up;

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

    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform cameraTransform;

    private void Awake()
    {
        rb.freezeRotation = true;
        OnDropItem();
    }

    private void OnEnable()
    {
        PickUpController.Instance.OnPickup += OnPickupItem;
        PickUpController.Instance.OnDrop += OnDropItem;


        rb.isKinematic = false;
    }

    private void OnDisable()
    {
        PickUpController.Instance.OnPickup -= OnPickupItem;
        PickUpController.Instance.OnDrop -= OnDropItem;

        rb.isKinematic = true;
    }

    private void ApplyMovementStats()
    {
        // Base values
        switch (baseState)
        {
            case BaseMovementState.Regular:
                leanForce = regularLeanForce;
                maxSpeed = regularMaxSpeed;
                friction = regularFriction;
                reverseResistance = regularReverseResistance;
                break;

            case BaseMovementState.Carry:
                leanForce = carryLeanForce;
                maxSpeed = carryMaxSpeed;
                friction = carryFriction;
                reverseResistance = carryReverseResistance;
                break;
        }

        // Surface modifiers
        if (surfaceState == SurfaceState.Sweat)
        {
            leanForce = sweatLeanForce;
            maxSpeed = sweatMaxSpeed;
            friction = sweatFriction;
            reverseResistance = sweatReverseResistance;
        }
    }


    public void OnPickupItem()
    {
        baseState = BaseMovementState.Carry;
        ApplyMovementStats();
    }

    public void OnDropItem()
    {
        baseState = BaseMovementState.Regular;
        ApplyMovementStats();
    }
    public void OnEnterSweat()
    {
        surfaceState = SurfaceState.Sweat;
        ApplyMovementStats();
    }

    public void OnExitSweat()
    {
        surfaceState = SurfaceState.Normal;
        ApplyMovementStats();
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

        Vector3 slopeMoveDir = Vector3.ProjectOnPlane(leanDir, groundNormal).normalized;

        Vector3 slopeDownDir = Vector3.ProjectOnPlane(Vector3.down, groundNormal).normalized;
        float uphillDot = Vector3.Dot(slopeMoveDir, -slopeDownDir);

        float slopeAngle = Vector3.Angle(groundNormal, Vector3.up);

        float slopeFactor = Mathf.InverseLerp(0f, walkableSlope, slopeAngle);
        float uphillMultiplier = Mathf.Lerp(1f, maxSlopeSpeedMultiplier, slopeFactor);
        float finalForce = leanForce * uphillMultiplier;

        if (slopeMoveDir.sqrMagnitude > 0.001f)
        {
            // Are we leaning against current momentum?
            float dot = Vector3.Dot(velocity.normalized, slopeMoveDir);
            float resistance = dot < 0f ? reverseResistance : 1f;

            rb.AddForce(slopeMoveDir * finalForce * resistance, ForceMode.Acceleration);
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

        groundNormal = Vector3.up;
        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out hit, 1.5f, groundMask))
        {
            isGrounded = true;
            groundNormal = hit.normal;
        }
        else
        {
            isGrounded = false;
        }
    }

    private void UpdateLean()
    {
        //if (!PickUpController.Instance.isHolding)
        //{
        //    carryMomentum = 0.0f;
        //    timeUntilDrop = 0.0f;
        //    return;
        //}

        float speed = rb.linearVelocity.magnitude;

        carryMomentum = speed / maxSpeed;

        //if (carryMomentum >= carryMomentumThreshold)
        //{
        //    timeUntilDrop += Time.deltaTime;

        //    if (timeUntilDrop >= graceTimeBeforeDrop)
        //    {
        //        PickUpController.Instance.DropObject();
        //    }
        //}
        //else
        //{
        //    timeUntilDrop -= Time.deltaTime;
        //    timeUntilDrop = Mathf.Max(0, timeUntilDrop);
        //}
    }
}
