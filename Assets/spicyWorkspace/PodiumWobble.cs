using System;
using System.Collections;
using UnityEngine;

public class PodiumWobble : MonoBehaviour
{   

    [SerializeField] public GameObject podiumObject;
    private Transform PodiumOriginalTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void Awake()
    {
        PodiumOriginalTransform = podiumObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter (Collision other)
    {
        if(other.gameObject.tag == "Player")
        {
            float collisionForce = other.relativeVelocity.magnitude;
            bool isRagdolling = other.rigidbody.isKinematic;

            HandleCollisionWobble(isRagdolling, collisionForce, other);
        }
    }

    public void HandleCollisionWobble(bool isRagdolling, float collisionForce ,Collision collider)
    {
        if(isRagdolling)
        {
                Debug.Log("ragdoll Wobble!");
            if(collisionForce > 1f)
            {
                // Add wobble effect here
                StartCoroutine(WobblePodiumCoroutine(collider.GetContact(0).normal,collisionForce * 10f));
            }
        }
        else
        {
                Debug.Log("Wobble!");
            if(collisionForce > 3f)
            {   
                
                StartCoroutine(WobblePodiumCoroutine(collider.GetContact(0).normal,collisionForce * 10f));
                // Add wobble effect here
            }
        }
    }

    
    IEnumerator WobblePodiumCoroutine(Vector3 collisionNormal, float force)
    {
        Quaternion baseRot = podiumObject.transform.localRotation;

        // Derive a proper tilt axis
        Vector3 localNormal = podiumObject.transform.InverseTransformDirection(collisionNormal);
        Vector3 planar = new Vector3(localNormal.x, 0f, localNormal.z).normalized;
        Vector3 axis = Vector3.Cross(Vector3.up, planar).normalized;

        float duration = Mathf.Clamp(force * 0.15f, 0.3f, 1.2f);
        float amplitude = Mathf.Clamp(force * 5f, 3f, 18f);
        float frequency = 12f;

        float t = 0f;

        while (t < duration)
        {
            float damp = 1f - (t / duration);
            damp *= damp;

            float angle = Mathf.Sin(t * frequency) * amplitude * damp;

            podiumObject.transform.localRotation =
                baseRot * Quaternion.AngleAxis(angle, axis);

            t += Time.deltaTime;
            yield return null;
        }

        podiumObject.transform.localRotation = baseRot;
    }

    // IEnumerator WobblePodiumCoroutine(Vector3 collisionNormal, float force)
    // {
    //     Vector3 originalRotation = podiumObject.transform.eulerAngles;
    //     Vector3 targetRotation = originalRotation + collisionNormal * force;
    //     float elapsedTime = 0f;
    //     float duration =force * 2f;

    //     while (elapsedTime < duration)
    //     {
    //         podiumObject.transform.eulerAngles = Vector3.Lerp(originalRotation, targetRotation, (elapsedTime / duration));
    //         elapsedTime += Time.deltaTime;
    //         Debug.Log("Wobbling...");
    //         yield return null;
    //     }

    //     while (elapsedTime > 0f)
    //     {
    //         podiumObject.transform.eulerAngles = Vector3.Lerp(originalRotation, -targetRotation, (elapsedTime / duration));
    //         elapsedTime -= Time.deltaTime;
    //         Debug.Log("Wobbling Back...");
    //         yield return null;
    //     }
    //     podiumObject.transform.eulerAngles = originalRotation;
    //     yield return null;
    // }


    
}
