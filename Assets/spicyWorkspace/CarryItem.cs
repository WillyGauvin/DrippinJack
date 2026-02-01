using NUnit.Framework;
using UnityEngine;

public class CarryItem : MonoBehaviour
{   

    [Header("Item Stats")]
    public float wetMeterCounter = 0;
    private float health = 1;

    [Header("Item States")]
    [SerializeField] public GameObject intactObject;
    [SerializeField] public GameObject brokenObject;
    public BoxCollider itemCollider;
    public bool isHeld = false;
    public bool isBroken = false;
    private float linearSpeed;
    public Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    private void Awake()
    {
        intactObject.SetActive(true);
        brokenObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(health == 0)
        {
            BreakObject();
        }
        if(isHeld)
        {
            wetMeterCounter += Time.deltaTime;
        }
        else if (!isHeld && health > 0)
        {
            wetMeterCounter -= Time.deltaTime/2;
            if(wetMeterCounter < 0)
            {
                wetMeterCounter = 0;
            }
        }
    }

    private void BreakObject()
    {   
        intactObject.SetActive(false);
        brokenObject.SetActive(true);
        itemCollider.enabled = false;
        isBroken = true;
    }

    void OnCollisionEnter(Collision collider)
    {      
        //floor
        if(collider.gameObject.layer == 16)
        {
            health -= 1;
        }

        linearSpeed = collider.relativeVelocity.magnitude;
        // wall
        
        
        if(collider.gameObject.layer == 15)
        {

            if(linearSpeed > 2f)
            {
                health -=1;
            }
        }
    }



}
