using UnityEngine;

public class CollisionComponent : MonoBehaviour
{
    [Header("Collision")]
    [SerializeField] private LayerMask collisionLayers;
    [SerializeField] private float minimumImpactSpeed;

    [Header("References")]
    [SerializeField] private Ragdoll ragDoll;

    private void OnCollisionEnter(Collision collision)
    {
        int otherLayer = collision.gameObject.layer;

        //If object we hit isn't in the fall collision layers
        if (((1 << otherLayer) & collisionLayers) == 0) return;

        Vector3 normal = collision.contacts[0].normal;

        float impactSpeed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity,-normal));

        Debug.Log("Impact Speed: " + impactSpeed);

        if (impactSpeed >= minimumImpactSpeed)
            ragDoll.TriggerRagdoll(-normal * impactSpeed, collision.contacts[0].point);
    }
}
