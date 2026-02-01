using UnityEngine;


public class DropOffPoint : MonoBehaviour
{   

    [Header ("Dropoff Variables")]
    [SerializeField] public GameObject placementOutline;

    private void Awake()
    {
        placementOutline.SetActive(false);
    }

    private void OnTriggerEnter(Collider player)
    {   
        if(player.gameObject.tag == "Player")
        {   
            PickUpController.Instance.objectPlacement = placementOutline;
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
            PickUpController.Instance.objectPlacement = null;
            DeactivateHighlight();
        }
    }


}
