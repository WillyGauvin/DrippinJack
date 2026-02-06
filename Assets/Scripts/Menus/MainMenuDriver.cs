using UnityEngine;
using System;
using UnityEngine.Animations.Rigging;

public class MainMenuDriver : MonoBehaviour
{
    public Animator animator;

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

    public void SetCarry(bool isCarry)
    {
        animator.SetBool("bIsCarrying", isCarry);
    }

    public void SetVelocity(Vector3 velocity)
    {
        animator.SetFloat("Speed", velocity.magnitude);
        float speedNormalized = Mathf.Clamp(velocity.magnitude / maxSpeed, 0.5f, 1f);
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
        float yawRate = deltaYaw / Time.deltaTime;
        yawRate = Mathf.Clamp(yawRate, -720f, 720f);
        float targetLeanValue = (float)Math.Tanh(yawRate * leanAmount * 0.01f);
        leanValue = Mathf.Lerp(leanValue, targetLeanValue, leanSmoothing * Time.deltaTime);

        animator.SetFloat("deltaYawNormalized", leanValue);
        previousYaw = currentYaw;
    }

    public void SetSlipping(bool isSlipping)
    {
        if (animator.GetFloat("Speed") > slipSpeedThreshold)
        {
            animator.SetBool("bIsSlipping", isSlipping);

            if (isSlipping && animator.GetBool("bIsCarrying") == true)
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

        animator.SetFloat("MomentumLean", 7.0f / 8.0f);

        //Get Curve Values
        // Hand IK
        float rightWeight = animator.GetFloat(HandR_IKCurveName);
        float leftWeight = animator.GetFloat(HandL_IKCurveName);

        rightHandIK.weight = rightWeight;
        leftHandIK.weight = leftWeight;
    }
}

