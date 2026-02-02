using UnityEngine;


public class DropOffPoint : MonoBehaviour
{   

    [Header ("Dropoff Variables")]
    [SerializeField] public GameObject placementOutline;
    [SerializeField] private Outline outline;

    private void Awake()
    {
        placementOutline.SetActive(false);
    }


    private void OnTriggerEnter(Collider player)
    {   
        if(player.gameObject.tag == "Player")
        {   
            PickUpController.Instance.objectPlacement = placementOutline;
            PickUpController.Instance.outline = outline;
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
            PickUpController.Instance.outline.enabled = false;
            PickUpController.Instance.outline = null;
        }
    }

}
