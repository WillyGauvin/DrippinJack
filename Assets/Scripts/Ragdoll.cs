using Unity.Cinemachine;
using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    private class BoneTransform
    {
        public Vector3 Position { get; set; }
        public Quaternion Rotation { get; set; }
    }

    private enum RagdollState
    {
        Walking,
        Ragdoll,
        StandingUp,
        ResettingBones
    }
    [SerializeField] private Transform armetureRoot;

    [SerializeField] private string faceUpStandUpStateName;
    [SerializeField] private string faceUpStandUpClipName;

    [SerializeField] private string faceDownStandUpStateName;
    [SerializeField] private string faceDownStandUpClipName;

    [SerializeField] private float timeToResetBones;
    private float elapsedResetBonesTime;

    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform playerRoot;

    private Rigidbody[] ragdollRigidbodies;
    private RagdollState currentState = RagdollState.Walking;
    private Animator animator;
    private float timeToWakeUp;
    [SerializeField] private Transform hipsBone;

    private BoneTransform[] faceUpStandUpBoneTransforms;
    private BoneTransform[] faceDownStandUpBoneTransforms;
    private BoneTransform[] ragdollBoneTransforms;
    private Transform[] bones;
    private bool isFacingUp;

    void Awake()
    {
        ragdollRigidbodies = armetureRoot.GetComponentsInChildren<Rigidbody>();
        animator = GetComponent<Animator>();

        bones = hipsBone.GetComponentsInChildren<Transform>();
        faceUpStandUpBoneTransforms = new BoneTransform[bones.Length];
        faceDownStandUpBoneTransforms = new BoneTransform[bones.Length];
        ragdollBoneTransforms = new BoneTransform[bones.Length];

        for (int boneIndex = 0; boneIndex < bones.Length; boneIndex++)
        {
            faceUpStandUpBoneTransforms[boneIndex] = new BoneTransform();
            faceDownStandUpBoneTransforms[boneIndex] = new BoneTransform();
            ragdollBoneTransforms[boneIndex] = new BoneTransform();
        }

        PopulateAnimationStartBoneTransforms(faceUpStandUpClipName, faceUpStandUpBoneTransforms);
        PopulateAnimationStartBoneTransforms(faceDownStandUpClipName, faceDownStandUpBoneTransforms);

        DisableRagdoll();
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case RagdollState.Walking:
                WalkingBehaviour();
                break;
            case RagdollState.Ragdoll:
                RagdollBehaviour();
                break;
            case RagdollState.StandingUp:
                StandingUpBehaviour();
                break;
            case RagdollState.ResettingBones:
                ResettingBonesBehavior();
                break;
        }
    }

    public void TriggerRagdoll(Vector3 force, Vector3 hitPoint)
    {
        EnableRagdoll();

        Rigidbody hitRigidbody = FindHitRigidbody(hitPoint);

        hitRigidbody.AddForceAtPosition(force, hitPoint, ForceMode.Impulse);

        currentState = RagdollState.Ragdoll;
        timeToWakeUp = Random.Range(5, 10);
    }

    private Rigidbody FindHitRigidbody(Vector3 hitPoint)
    {
        Rigidbody closestRigidbody = null;
        float closestDistance = 0;

        foreach (var rigidbody in ragdollRigidbodies)
        {
            float distance = Vector3.Distance(rigidbody.position, hitPoint);

            if (closestRigidbody == null || distance < closestDistance)
            {
                closestDistance = distance;
                closestRigidbody = rigidbody;
            }
        }

        return closestRigidbody;
    }

    private void DisableRagdoll()
    {
        //// Cache world transform
        //Transform ragdollTransform = transform;
        //Transform originalParent = ragdollTransform.parent;

        //Vector3 worldPos = ragdollTransform.position;
        //Quaternion worldRot = ragdollTransform.rotation;

        //// Detach ragdoll
        //ragdollTransform.SetParent(null, true);

        //// Move player root to ragdoll
        //playerRoot.position = worldPos;
        //playerRoot.rotation = Quaternion.Euler(0f, worldRot.eulerAngles.y, 0f);

        //// Reattach ragdoll
        //ragdollTransform.SetParent(playerRoot, true);

        //// Reset local space
        //ragdollTransform.localPosition = Vector3.zero;
        //ragdollTransform.localRotation = Quaternion.identity;

        //foreach (var rb in ragdollRigidbodies)
        //    rb.isKinematic = true;

        //animator.enabled = true;
        //playerMovement.enabled = true;

        foreach (var rigidbody in ragdollRigidbodies)
        {
            rigidbody.isKinematic = true;
        }

        //Vector3 worldPosition = transform.position;

        //playerRoot.transform.position = worldPosition;

        //transform.localPosition = Vector3.zero;

        animator.enabled = true;
        playerMovement.enabled = true;
        //_characterController.enabled = true;
    }

    private void EnableRagdoll()
    {
        foreach (var rigidbody in ragdollRigidbodies)
        {
            rigidbody.isKinematic = false;
        }

        animator.enabled = false;
        playerMovement.enabled = false;
        //_characterController.enabled = false;
    }

    private void WalkingBehaviour()
    {

    }

    private void RagdollBehaviour()
    {
        timeToWakeUp -= Time.deltaTime;

        if (timeToWakeUp <= 0.0f)
        {
            isFacingUp = hipsBone.up.y < 0;


            AlignRotationToHips();
            AllignPositionToHips();

            PopulateBoneTransforms(ragdollBoneTransforms);

            currentState = RagdollState.ResettingBones;
            elapsedResetBonesTime = 0.0f;
        }
    }

    private void StandingUpBehaviour()
    {
        if(animator.GetCurrentAnimatorStateInfo(0).IsName(GetStandUpStateName()) == false)
        {
            currentState = RagdollState.Walking;
        }
    }

    private void ResettingBonesBehavior()
    {
        elapsedResetBonesTime += Time.deltaTime;
        float elapsedPercentage = elapsedResetBonesTime / timeToResetBones;

        BoneTransform[] standUpBoneTransforms = GetStandUpBoneTransforms();

        for (int boneIndex = 0; boneIndex < bones.Length; boneIndex++)
        {
            bones[boneIndex].localPosition = Vector3.Lerp(
                ragdollBoneTransforms[boneIndex].Position,
                standUpBoneTransforms[boneIndex].Position,
                elapsedPercentage);

            bones[boneIndex].localRotation = Quaternion.Lerp(
                ragdollBoneTransforms[boneIndex].Rotation,
                standUpBoneTransforms[boneIndex].Rotation,
                elapsedPercentage);
        }

        if (elapsedPercentage >= 1.0f)
        {
            currentState = RagdollState.StandingUp;
            DisableRagdoll();

            animator.Play(GetStandUpStateName(), 0, 0);
        }
    }

    private void AlignRotationToHips()
    {
        Vector3 originalHipsPosition = hipsBone.position;
        Quaternion originalHipsRotation = hipsBone.rotation;

        // Get hips forward in world space
        Vector3 desiredDirection = hipsBone.forward;

        desiredDirection = Quaternion.AngleAxis(-90f, Vector3.up) * desiredDirection;

        desiredDirection.y = 0.0f;
        desiredDirection.Normalize();

        Quaternion fromToRotation = Quaternion.FromToRotation(transform.forward, desiredDirection);

        transform.rotation *= fromToRotation;

        hipsBone.position = originalHipsPosition;
        hipsBone.rotation = originalHipsRotation;
    }

    private void AllignPositionToHips()
    {
        Vector3 originalHipsPosition = hipsBone.position;
        
        //MAKE SURE THIS IS THE PLAYER OBJECT TRANSFORM NOT THE PLAYEROBJECT
        transform.position = hipsBone.position;

        //Vector3 positionOffset = GetStandUpBoneTransforms()[0].Position;

        //positionOffset = armetureRoot.TransformVector(positionOffset);

        //positionOffset.y = 0f;

        //Quaternion yawOnly = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        //positionOffset = yawOnly * positionOffset;


        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo))
        {
            transform.position = new Vector3(transform.position.x, hitInfo.point.y, transform.position.z);
        }

        hipsBone.position = originalHipsPosition;
    }

    private void PopulateBoneTransforms(BoneTransform[] boneTransforms)
    {
        for (int boneIndex = 0; boneIndex < boneTransforms.Length; boneIndex++)
        {
            boneTransforms[boneIndex].Position = bones[boneIndex].localPosition;
            boneTransforms[boneIndex].Rotation = bones[boneIndex].localRotation;
        }
    }

    private void PopulateAnimationStartBoneTransforms(string clipName, BoneTransform[] boneTransforms)
    {
        Vector3 posiitonBeforeSampling = transform.position;
        Quaternion rotationBeforeSampling = transform.rotation;

        foreach(AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
            {
                //MAX SURE GAMEOBJECT MEANS THE PLAYER OBJECT NOT THE PLAYERPREFAB
                clip.SampleAnimation(gameObject, 0);
                PopulateBoneTransforms(boneTransforms);
                break;
            }
        }

        transform.position = posiitonBeforeSampling;
        transform.rotation = rotationBeforeSampling;
    }

    private string GetStandUpStateName()
    {
        return isFacingUp ? faceUpStandUpStateName : faceDownStandUpStateName;
    }
    
    private BoneTransform[] GetStandUpBoneTransforms()
    {
        return isFacingUp ? faceUpStandUpBoneTransforms : faceDownStandUpBoneTransforms;
    }
}