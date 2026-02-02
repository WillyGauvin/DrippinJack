using UnityEngine;

public class SweatPuddle : MonoBehaviour
{
    [SerializeField] private LayerMask collidingLayers;

    [SerializeField] private SweatHandler handler;

    public void Init(SweatHandler handler)
    {
        this.handler = handler;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (handler == null) return;
        if (((1 << other.gameObject.layer) & collidingLayers) == 0) return;

        handler.ColliderEnteredPuddle(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (handler == null) return;
        if (((1 << other.gameObject.layer) & collidingLayers) == 0) return;

        handler.ColliderExitedPuddle(other);
    }
}
