using UnityEngine;


public class DropOffPoint : MonoBehaviour
{   

    [Header ("Dropoff Variables")]

    public GameObject placement;
    [SerializeField] public GameObject placementOutline;
    public PickUpController pickUpController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void OnAwake()
    {
        placementOutline.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        if(pickUpController.canPlaceObject && pickUpController.isHolding)
        {
            ActivateHighlight();
        }
        else
        {
            DeactivateHighlight();
        }
    }

    private void OnTriggerEnter(Collider player)
    {   

        if(player.gameObject.tag == "Player")
        {   

            PickUpController pickUpController = player.GetComponentInChildren<PickUpController>();        
            
            
            pickUpController.canPlaceObject = true;
            pickUpController.objectPlacement = placement;
            

        }
    }

    public void ActivateHighlight()
    {
        placementOutline.SetActive(true);
    }

    public void DeactivateHighlight()
    {
        placementOutline.SetActive(false);
    }


    private void OnTriggerExit(Collider player)
    {   
        if(player.gameObject.tag == "Player")
        {
            PickUpController pickUpController = player.GetComponentInChildren<PickUpController>();
            pickUpController.canPlaceObject = false;
            pickUpController.objectPlacement = null;
            
        }
    }


}
