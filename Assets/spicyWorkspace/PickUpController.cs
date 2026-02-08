using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]

public class PickUpController : MonoBehaviour
{
    public static PickUpController Instance { get; private set; }

    [Header("Pick Up Settings")]
    [SerializeField] Transform holdArea;
    [SerializeField] private LayerMask CarryLayer;
    public bool isPodiumUsed;
    public bool cannotPickUp = false;
    bool isSweating = false;
    public List<GameObject> sweatEmittors = new List<GameObject>();
    private CarryItem heldItem;
    public CarryItem outlinedItem;
    public bool isHolding = false;
    [SerializeField] private float maxSweat = 45f;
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
                objectPlacement.SetActive(canPlaceObject);
            }
            else
            {   

                objectPlacement.SetActive(false);
            }
        }
        else
        {
            canPlaceObject = false;
        }

        if(!isHolding)
        {   
            if(isSweating)
            {
                foreach (var emittorGameobject in sweatEmittors)
                {   
                    Debug.Log("Not Sweating!");
                    emittorGameobject.SetActive(false);
                    isSweating = false;
                }

            }

            RaycastHit hit;
            CarryItem nearbyItem = null;
            if (Physics.SphereCast(transform.position + (Vector3.up * 1.2f), 0.5f, transform.forward, out hit, pickUpRange, CarryLayer))
            {   
                nearbyItem = hit.transform.GetComponent<CarryItem>();
                if(isHolding && heldItem == nearbyItem)
                {
                    nearbyItem = null;
                }
            }

            if(outlinedItem != nearbyItem)
            {   
                if (outlinedItem != null)
                {   
                    outlinedItem.outline.enabled = false;
                }

                outlinedItem = nearbyItem;

                if (outlinedItem != null)
                {
                    outlinedItem.outline.enabled = true;
                }
            }
        }
        if(isHolding && outlinedItem != null)
        {
            outlinedItem.outline.enabled = false;
            outlinedItem = null;
        }

        if(isHolding)
        {   
            if(!isSweating)
            {   
                if(heldItem.wetMeterCounter > (maxSweat * 0.75f))
                {
                    foreach (var emittorGameobject in sweatEmittors)
                    {   
                        Debug.Log("Sweating!") ;
                        emittorGameobject.SetActive(true);
                        
                        isSweating = true;

                        AudioManager.Instance.PlayAt(AudioEvents.Instance.environment_sweatDroplets, transform.position);
                    }
                }
            }
            if(heldItem.wetMeterCounter >= maxSweat)
            {
                DropObject();
            }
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

    void PickUpObject(GameObject pickObj)
    {
        if (isHolding || heldItem != null) return;

        if(heldItem = pickObj.GetComponent<CarryItem>())
        {

            isHolding = true;

            heldItem.Hold(holdArea);

            OnPickup?.Invoke();

            AudioManager.Instance.PlayAt(AudioEvents.Instance.environment_pickupVase, pickObj.transform.position);
        }
    }

    void PlaceObject()
    {   
        if(!isHolding || heldItem == null || isPodiumUsed) return;

        else if(objectPlacement != null)
        {   
            if(canPlaceObject)
            {
                heldItem.Place(objectPlacement.transform.position);
                heldItem = null;
                isHolding = false;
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

        if (objectPlacement != null)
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
            if(outlinedItem != null)
            {   
                if(cannotPickUp) return;
                PickUpObject(outlinedItem.gameObject);
                
            }

        }

        
    }
}
