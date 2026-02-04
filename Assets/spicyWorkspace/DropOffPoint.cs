using UnityEngine;


public class DropOffPoint : MonoBehaviour
{   

    [Header ("Dropoff Variables")]
    [SerializeField] public GameObject placementOutline;
    public bool isUsed;
    public bool isPlayerNearby = false;
    public LayerMask carryLayer;


    private void Awake()
    {
        placementOutline.SetActive(false);
        CheckPodium();
    }

    void Update()
    {
        Debug.DrawRay(transform.position + Vector3.up * 0.1f, Vector3.up, Color.blue);
        if(isPlayerNearby)
        {
            CheckPodium();
            PickUpController.Instance.isPodiumUsed = isUsed;
        }

    }


    private void OnTriggerEnter(Collider player)
    {   

        if(player.gameObject.tag == "Player")
        {   
            CheckPodium();
            PickUpController.Instance.objectPlacement = placementOutline;
            isPlayerNearby = true;
            
        }
    }
    

    public void ActivateHighlight()
    {
        placementOutline.SetActive(true);
    }

    private void CheckPodium()
    {
        //shoot upwards to check if podium is occupied
        if(Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.up, 1,carryLayer))
        {
            isUsed = true;

        }
        else
        {
            isUsed = false;
        }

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
            isPlayerNearby = false;
            
        }
    }

}
