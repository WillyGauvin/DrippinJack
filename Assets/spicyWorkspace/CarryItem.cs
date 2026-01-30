using UnityEngine;

public class CarryItem : MonoBehaviour
{   

    [Header("Item Stats")]
    public float wetMeterCounter = 0;
    private float health = 1;

    [Header("Item States")]
    [SerializeField] public GameObject intactObject;
    [SerializeField] public GameObject brokenObject;
    BoxCollider itemCollider;
    public bool isHeld = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Awake()
    {
        intactObject.SetActive(true);
        brokenObject.SetActive(false);
        itemCollider = GetComponent<BoxCollider>();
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
    }

    void OnCollisionEnter(Collision collider)
    {   
        if(collider.gameObject.name == "Ground")
        {
            health -= 1;
        }
    }

}
