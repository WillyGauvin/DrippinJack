using UnityEngine;
using System;
using UnityEngine.Animations.Rigging;

public class AnimatorDriver : MonoBehaviour
{
    public Animator animator;
    public Rigidbody rb;

    public float minRunAnimSpeed = 0.7f;
    public float maxSpeed = 8f; //used to calculate play rate multiplier
    public float leanAmount = 5f;
    public float leanSmoothing = 5f;
    public float slipSpeedThreshold = 2f;

    public TwoBoneIKConstraint rightHandIK;
    public TwoBoneIKConstraint leftHandIK;

    // Names of animator parameters
    public string HandR_IKCurveName = "EnableHandRIK";
    public string HandL_IKCurveName = "EnableHandLIK";


    float previousYaw;
    float leanValue;

    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;


    void Awake()
    {
        previousYaw = transform.eulerAngles.y;
    }

    void Update()
    {
        float deltaTime = Time.deltaTime;

        if (deltaTime <= 0f)
        {
            previousYaw = transform.eulerAngles.y;
            animator.SetFloat("deltaYawNormalized", 0f);
            return;
        }
        animator.speed = 1f;

        animator.SetBool("bIsCarrying", PickUpController.Instance.isHolding);

        animator.SetFloat("MomentumLean", playerMovement.CarryMomentum);

        //Set Speed
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;
        animator.SetFloat("Speed", speed);

        float speedNormalized = Mathf.Clamp(speed / maxSpeed, 0.5f, 1f);
        animator.SetFloat("SpeedNormalized", speedNormalized);

        //Set Direction Params
        Vector3 velDir = velocity.normalized;

        float fVectorMag = Vector3.Dot(transform.forward, velDir);
        float rVectorMag = Vector3.Dot(transform.right, velDir);

        animator.SetFloat("FVectorMag", fVectorMag);
        animator.SetFloat("RVectorMag", rVectorMag);

        //Set Steering Lean Value
        float currentYaw = transform.eulerAngles.y;
        float deltaYaw = Mathf.DeltaAngle(previousYaw, currentYaw) * Mathf.Sign(fVectorMag);
        float yawRate = deltaYaw / deltaTime;
        yawRate = Mathf.Clamp(yawRate, -720f, 720f);
        float targetLeanValue = (float)Math.Tanh(yawRate * leanAmount * 0.01f);
        leanValue = Mathf.Lerp(leanValue, targetLeanValue, leanSmoothing * deltaTime);

        animator.SetFloat("deltaYawNormalized", leanValue );
        previousYaw = currentYaw;

        //Get Curve Values
        // Hand IK
        float rightWeight = animator.GetFloat(HandR_IKCurveName);
        float leftWeight = animator.GetFloat(HandL_IKCurveName);

        rightHandIK.weight = rightWeight;
        leftHandIK.weight = leftWeight;

        if (animator.GetFloat("Speed") > slipSpeedThreshold)
            {

            animator.SetBool("bIsSlipping", playerMovement.AnimSurfaceState == PlayerMovement.SurfaceState.Sweat);

                if (animator.GetBool("bIsSlipping") == true && animator.GetBool("bIsCarrying") == true)
                {
                    animator.SetLayerWeight(3, Mathf.MoveTowards(animator.GetLayerWeight(3), (animator.GetBool("bIsSlipping") && animator.GetBool("bIsCarrying")) ? 1f : 0f, 6f * Time.deltaTime));
                }
                else
                {
                animator.SetLayerWeight(3, Mathf.MoveTowards(animator.GetLayerWeight(3), (animator.GetBool("bIsSlipping") && animator.GetBool("bIsCarrying")) ? 0f : 0f, 6f * Time.deltaTime));
                }
            }
        else
            {
            animator.SetBool("bIsSlipping", false);
            animator.SetLayerWeight(3, 0.0f);
            }

        }
}

