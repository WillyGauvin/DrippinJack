using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class CollisionComponent : MonoBehaviour
{
    private class HitList
    {
        public Vector3 Position = Vector3.zero;
        public Vector3 Direction = Vector3.zero;
    }

    [Header("Collision")]
    [SerializeField] private LayerMask collisionLayers;
    [SerializeField] private float minimumImpactSpeed;
    private Rigidbody rb;

    [Header("References")]
    [SerializeField] private Ragdoll ragDoll;

    [Header("Debug")]
    [SerializeField] private bool logCollisionSpeeds = false;

    private List<HitList> hitList = new List<HitList>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        int otherLayer = collision.gameObject.layer;

        //If object we hit isn't in the fall collision layers
        if (((1 << otherLayer) & collisionLayers) == 0) return;

        Vector3 normal = collision.contacts[0].normal;

        float impactSpeed = collision.relativeVelocity.magnitude;


#if UNITY_EDITOR
        HitList newList = new HitList();
        newList.Position = collision.contacts[0].point;
        newList.Direction = normal * impactSpeed;
        hitList.Add(newList);
#endif

        if (impactSpeed >= minimumImpactSpeed)
        {
            ragDoll.TriggerRagdoll(normal * impactSpeed, collision.contacts[0].point);
            PickUpController.Instance.DropObject();
        }
        if(logCollisionSpeeds)
        {
            Debug.Log(impactSpeed);
        }
    }

    private void Update()
    {
        foreach (HitList hit in hitList)
        {
            Debug.DrawRay(hit.Position, hit.Direction);
        }
    }
}