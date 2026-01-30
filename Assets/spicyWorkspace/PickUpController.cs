using UnityEngine;
using UnityEngine.InputSystem;

public class PickUpController : MonoBehaviour
{
   [Header("Pick Up Settings")]
   [SerializeField] Transform holdArea;
   [SerializeField] private LayerMask CarryLayer;
    private GameObject heldObject;
    private Rigidbody heldObjectRb;
    public InputActionReference interact;

    [Header("physics settings")]
    [SerializeField] private float pickUpRange = 5f;
    [SerializeField] private float pickUpForce = 150f;
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward, Color.red);

        if(heldObject != null)
        {   
            Debug.Log("Moving Object");
            MoveObject();
        }

    }

    void PickUpObject(GameObject pickObj)
    {
        if(pickObj.GetComponent<Rigidbody>())
        {
            heldObjectRb = pickObj.GetComponent<Rigidbody>();
            heldObjectRb.useGravity = false;
            heldObjectRb.linearDamping = 10;
            heldObjectRb.constraints = RigidbodyConstraints.FreezeRotation;

            heldObjectRb.transform.parent = holdArea;
            heldObject = pickObj;
        }
    }

    void MoveObject()
    {
        if (Vector3.Distance(heldObject.transform.position, holdArea.position) > 0.1f)
        {
            Vector3 moveDirection = holdArea.position - heldObject.transform.position;
            heldObjectRb.AddForce(moveDirection * pickUpForce);
        }
    }

    void DropObject()
    {

            heldObjectRb.useGravity = true;
            heldObjectRb.linearDamping = 1;
            heldObjectRb.constraints = RigidbodyConstraints.None;

            heldObjectRb.transform.parent = null;
            heldObject = null;
            
        
        
    }

    private void Interact(InputAction.CallbackContext ctx)
    {   
        Debug.Log("Picking up");
        // if (!ctx.performed) return;
        if(heldObject == null)
            {
            Debug.Log("Picked up");
                RaycastHit hit;
                Debug.DrawRay(transform.position, transform.forward, Color.red);
                if(Physics.Raycast(transform.position, transform.forward, out hit, pickUpRange, CarryLayer))
                {   
                    PickUpObject(hit.transform.gameObject);
                }
            }
        else
        {
                DropObject();
        }
        
    }

    private void OnEnable()
    {   
        interact.action.Enable();
        // interact.action.performed += Interact;
        interact.action.started += Interact;
    }

    private void OnDisable()
    {
        interact.action.started -= Interact;
        // interact.action.performed += Interact;
        interact.action.Disable();
    }


}
