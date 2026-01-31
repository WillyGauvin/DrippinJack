using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    private enum RagdollState
    {
        Walking,
        Ragdoll,
    }


    private Rigidbody[] ragdollRigidbodies;
    private RagdollState currentState = RagdollState.Walking;
    private Animator animator;
    private float timeToWakeUp;
    [SerializeField] private Transform hipsBone;

    void Awake()
    {
        ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        animator = GetComponent<Animator>();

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
        foreach (var rigidbody in ragdollRigidbodies)
        {
            rigidbody.isKinematic = true;
        }

        animator.enabled = true;
        //_characterController.enabled = true;
    }

    private void EnableRagdoll()
    {
        foreach (var rigidbody in ragdollRigidbodies)
        {
            rigidbody.isKinematic = false;
        }

        animator.enabled = false;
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
            AllignPositionToHips();

            currentState = RagdollState.Walking;
            DisableRagdoll();
        }
    }

    private void AllignPositionToHips()
    {
        Vector3 originalHipsPosition = hipsBone.position;
        
        //MAKE SURE THIS IS THE PLAYER OBJECT TRANSFORM NOT THE PLAYEROBJECT
        transform.position = hipsBone.position;


        if(Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo))
        {
            transform.position = new Vector3(transform.position.x, hitInfo.point.y, transform.position.z);
        }

        hipsBone.position = originalHipsPosition;

    }
}