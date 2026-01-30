using UnityEngine;

public class DropOffPoint : MonoBehaviour
{   

    [Header ("Dropoff Variables")]

    public GameObject placement;
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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

    private void OnTriggerExit(Collider player)
    {   
        if(player.gameObject.name == "Player")
        {
            PickUpController pickUpController = player.GetComponentInChildren<PickUpController>();
            pickUpController.canPlaceObject = false;
            pickUpController.objectPlacement = null;
        }
    }


}
