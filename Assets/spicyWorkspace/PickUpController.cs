using System;
using UnityEngine;

[DefaultExecutionOrder(-50)]

public class PickUpController : MonoBehaviour
{
    public static PickUpController Instance { get; private set; }

    [Header("Pick Up Settings")]
    [SerializeField] Transform holdArea;
    [SerializeField] private LayerMask CarryLayer;

    private CarryItem heldItem;

    public bool isHolding = false;
    [SerializeField] private float maxSweat = 15f;
    public Outline outline;
    [HideInInspector] public bool isCarryItemBroken;

    [Header("Placement Settings")]
    [SerializeField] private float pickUpRange = 1.5f;
    [SerializeField] private float facingDotThreshold = 0.3f;
    [SerializeField] private float minFacingDistance = 0.6f;

    private float dot;
    private bool canPlaceObject = false;
    [HideInInspector] public GameObject objectPlacement = null;

    public Action OnDrop;
    public Action OnPickup;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void OnEnable()
    {
        PlayerController.OnInteract += Interact;
    }

    private void OnDisable()
    {
        PlayerController.OnInteract -= Interact;
    }

    void Update()
    {
        if(objectPlacement != null)
        {   
            Debug.DrawRay(transform.position + (Vector3.up * 1.2f), transform.forward * pickUpRange, Color.red);
            // Horizontal-only facing check
            canPlaceObject = isFacingTowards();
            if (isHolding)
            {
                outline.enabled = false;
                objectPlacement.SetActive(canPlaceObject);
            }
            else
            {
                outline.enabled = canPlaceObject;
                objectPlacement.SetActive(false);

            
            }
        }
        else
        {
            canPlaceObject = false;
        }
       
    }

    private bool isFacingTowards()
    {       
        Vector3 toPodium = objectPlacement.transform.position - transform.position;
        float dist = toPodium.magnitude;
        Vector3 forward = transform.forward;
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
        return dist <= minFacingDistance || dot >= facingDotThreshold;
    }


    void FixedUpdate()
    {
        if(isHolding)
        {   
            if(heldItem.wetMeterCounter >= maxSweat)
            {
                DropObject();
            }
        }
    }

    void PickUpObject(GameObject pickObj)
    {
        if (isHolding || heldItem != null) return;

        if(heldItem = pickObj.GetComponent<CarryItem>())
        {
            isHolding = true;

            heldItem.Hold(holdArea);

            OnPickup?.Invoke();
        }
    }

    void PlaceObject()
    {   
        if(!isHolding || heldItem == null) return;

        else if(objectPlacement != null)
        {   
            if(canPlaceObject)
            {
                heldItem.Place(objectPlacement.transform.position);
                heldItem = null;
                isHolding = false;
                outline.enabled = false;
                objectPlacement.SetActive(false);

                OnDrop?.Invoke();
            }     
        }
    }

    public void DropObject()
    {
        if (!isHolding || heldItem == null) return;


        heldItem.Drop();

        heldItem = null;
        isHolding = false;

        if (objectPlacement)
        {
            objectPlacement.SetActive(false);
            objectPlacement = null;
        }

        OnDrop?.Invoke();
    }

    private void Interact()
    {
        if (heldItem)
        {
            if (canPlaceObject)
            {
                PlaceObject();
            }
            else
            {
                DropObject();
            }
        }
        else
        {
            RaycastHit hit;

            if (Physics.SphereCast(transform.position + (Vector3.up * 1.2f), 0.5f, transform.forward, out hit, pickUpRange, CarryLayer))
            {
                PickUpObject(hit.transform.gameObject);
            }
        }

        
    }
}
