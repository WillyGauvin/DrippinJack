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
    [SerializeField] float freeSlopeAngle = 10f;
    [SerializeField] float heavySlopeAngle = 20f;
    [SerializeField] private float maxSlopeSpeedMultiplier = 0.1f;
    [SerializeField] private float slideSlope = 35.0f;
    [SerializeField] private float slideForce = 5.0f;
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

    private float excessSpeed;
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

        Vector3 horizontalVel = new Vector3(velocity.x,0f,velocity.z);

        // Calculate how much speed is above max
        excessSpeed = Mathf.Max(0f, horizontalVel.magnitude - maxSpeed);

        Vector3 leanDir = forward * input.y + right * input.x;

        float slopeAngle = Vector3.Angle(groundNormal, Vector3.up);

        Vector3 slopeDownDir = Vector3.ProjectOnPlane(Vector3.down, groundNormal).normalized;

        Vector3 slopeMoveDir = Vector3.ProjectOnPlane(leanDir, groundNormal);
        if (slopeMoveDir.sqrMagnitude > 0.0001f)
            slopeMoveDir.Normalize();

        bool movingDownhill = false;

        Vector3 slopeVelocity =
            Vector3.ProjectOnPlane(rb.linearVelocity, groundNormal);

        if (slopeVelocity.sqrMagnitude > 0.01f)
        {
            movingDownhill =
                Vector3.Dot(slopeVelocity.normalized, slopeDownDir) > 0.1f;
        }


        //Uphill Speed Reduction
        float slopeFactor;

        if (slopeAngle <= freeSlopeAngle)
        {
            slopeFactor = 0f; // no penalty
        }
        else
        {
            slopeFactor = Mathf.InverseLerp(freeSlopeAngle, heavySlopeAngle, slopeAngle);
        }

        float uphillMultiplier = Mathf.Lerp(1f, maxSlopeSpeedMultiplier, slopeFactor);

        float finalForce = leanForce * uphillMultiplier;

        //Movement Force
        if (slopeMoveDir.sqrMagnitude > 0.001f)
        {
            float allowedSpeed = maxSpeed + excessSpeed;

            float speedFactor = Mathf.Clamp01(
                (allowedSpeed - horizontalVel.magnitude) / maxSpeed
            );

            float momentumDot = velocity.sqrMagnitude > 0.01f
                ? Vector3.Dot(velocity.normalized, slopeMoveDir)
                : 1f;

            float resistance = momentumDot < 0f ? reverseResistance : 1f;

            rb.AddForce(
                slopeMoveDir * finalForce * resistance * speedFactor,
                ForceMode.Acceleration
            );
        }

        // Friction
        if (input.sqrMagnitude < 0.01f)
        {
            float downhillFactor = Mathf.InverseLerp(0f, slideSlope, slopeAngle);

            float frictionMultiplier = movingDownhill ? Mathf.Lerp(0.6f, 0.1f, downhillFactor) : 1f;

            rb.AddForce(-velocity * friction * frictionMultiplier, ForceMode.Acceleration);
        }

        //Slope Gravity
        if (isGrounded)
        {
            Vector3 gravityAlongSlope = Vector3.ProjectOnPlane(Physics.gravity, groundNormal);

            rb.AddForce(gravityAlongSlope, ForceMode.Acceleration);
        }

        if (isGrounded && slopeAngle > slideSlope)
        {
            rb.AddForce(slopeDownDir * slideForce, ForceMode.Acceleration);
        }


        //if (!movingDownhill)
        //{
        //    Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        //    // Clamp horizontal speed only (important!)
        //    if (horizontalVel.magnitude > maxSpeed)
        //    {
        //        horizontalVel = horizontalVel.normalized * maxSpeed;
        //        rb.linearVelocity = new Vector3(horizontalVel.x, rb.linearVelocity.y, horizontalVel.z);
        //    }
        //}
    }

    private Vector3 lastGroundNormal = Vector3.up;
    private void Update()
    {
        UpdateLean();

        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out hit, 1.5f, groundMask))
        {
            isGrounded = true;
            groundNormal = hit.normal;
            lastGroundNormal = hit.normal;
        }
        else
        {
            isGrounded = false;
            groundNormal = lastGroundNormal;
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
