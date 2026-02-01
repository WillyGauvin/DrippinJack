using System;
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
    public bool isHolding = false;
    public float maxSweat = 10f;
    private CarryItem heldCarryItem;
    public GameObject orientation;


    [Header("Placement Settings")]
    private float dot;
    private Vector3 dirToPodium;
    [SerializeField] private float facingDotThreshold = 0.3f;
    [SerializeField] private float minFacingDistance = 0.6f;

    public bool canPlaceObject = false;
    public GameObject objectPlacement = null;

    [Header("Physics Settings")]
    [SerializeField] private float pickUpRange = 5f;
    public Action OnDrop;
    public Action OnPickup;
   

    void Update()
    {   

        // if(isHolding)
        // {
        //     MoveObject();
        // }
        Debug.DrawRay(orientation.transform.position + (Vector3.up * 1.2f), orientation.transform.forward, Color.red );
        if(objectPlacement != null && heldObject != null)
        {   
            Transform origin = orientation.transform;

            Vector3 toPodium = objectPlacement.transform.position - origin.position;
            float dist = toPodium.magnitude;

            // Horizontal-only facing check
            Vector3 forward = origin.forward;
            toPodium.y = 0f;
            forward.y = 0f;

            if (toPodium.sqrMagnitude > 0.0001f && forward.sqrMagnitude > 0.0001f)
            {
                toPodium.Normalize();
                forward.Normalize();
                dot = Vector3.Dot(forward, toPodium);
            }
            else
            {
                dot = 1f; 
            }
            canPlaceObject = dist <= minFacingDistance || dot >= facingDotThreshold;
        }
        else
        {
            canPlaceObject = false;
        }

    }



    void FixedUpdate()
    {
        if(isHolding)
        {   
            MoveObject();
            
            if(heldCarryItem.wetMeterCounter >= maxSweat)
            {
                DropObject();
            }
        }
    }

    void PickUpObject(GameObject pickObj)
    {
        if(pickObj.GetComponent<Rigidbody>())
        {
            heldObject = pickObj;
            heldObjectRb = pickObj.GetComponent<Rigidbody>();
            heldCarryItem = pickObj.GetComponent<CarryItem>();

            heldObjectRb.useGravity = false;
            
            heldObjectRb.linearDamping = 5;
            heldObjectRb.constraints = RigidbodyConstraints.FreezeRotation;


            heldObjectRb.transform.parent = holdArea;
            heldObject.transform.rotation = Quaternion.Euler(0f,0f,0f);
            heldCarryItem.isHeld = true;
            isHolding = true;

            OnPickup?.Invoke();
        }
    }

    void MoveObject()
    {   
        if(heldObject == null) return;
        heldObjectRb.transform.position = Vector3.Lerp(
            heldObjectRb.transform.position,
            holdArea.position + (Vector3.right * 0.2f),
            15 * Time.deltaTime
        );
        heldObject.transform.rotation = Quaternion.Euler(0f,0f,0f);
        if(canPlaceObject)
        {
            objectPlacement.SetActive(true);
        }


    }

    void PlaceObject()
    {   
        if(!isHolding) return;
        else if(objectPlacement != null)
        {   
            if(canPlaceObject)
            {   
                Debug.Log("Placing Object");
                heldObjectRb.useGravity = true;
                heldObjectRb.linearDamping = 1;
                heldObjectRb.constraints = RigidbodyConstraints.None;
                heldObjectRb.transform.position = objectPlacement.transform.position;
                heldObjectRb.transform.parent = null;
                heldObject.GetComponent<CarryItem>().isHeld = false;
                heldObject.transform.position = objectPlacement.transform.position;
                // heldObjectRb.transform.


                heldObject = null;
                isHolding = false;
                objectPlacement.SetActive(false);
                objectPlacement = null;

                OnDrop?.Invoke();
            }     
        }
    }

    public void DropObject()
    {
        Debug.Log("Dropping Object");
        heldObjectRb.useGravity = true;
        heldObjectRb.linearDamping = 1;
        heldObjectRb.constraints = RigidbodyConstraints.None;
        heldObject.GetComponent<CarryItem>().isHeld = false;

        heldObjectRb.transform.parent = null;
        heldObject = null;
        isHolding = false;
        objectPlacement.SetActive(false);
        objectPlacement = null;

        OnDrop?.Invoke();
    }

    private void Interact(InputAction.CallbackContext ctx)
    {   
        
        // if (!ctx.performed) return;
        if(heldObject == null)
        {
            RaycastHit hit;
            // if(Physics.SphereCast(orientation.transform.position, 0.8f, orientation.transform.forward,  out hit, pickUpRange, CarryLayer))
            if(Physics.Raycast(orientation.transform.position + (Vector3.up * 1.2f) , orientation.transform.forward,  out hit, pickUpRange, CarryLayer))
            {   
                PickUpObject(hit.transform.gameObject);
                Debug.Log("Picked up");
                
            }
        }
        else if(canPlaceObject && heldObject != null)
        {
            PlaceObject();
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
        interact.action.Disable();
        // interact.action.performed -= Interact;
    }


}
