using UnityEngine;

public class CollectionArea : MonoBehaviour
{

    [SerializeField] public LayerMask carryLayer;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(((1 << other.gameObject.layer) & carryLayer.value) != 0)
        {   
            Debug.Log("Registering Item");
            CarryItem item = other.gameObject.GetComponent<CarryItem>();
            if(item != null){   
                if(GameFlowManager.Instance.deliveredItems.Contains(item)) return;
                GameFlowManager.Instance.UnregisterItem(item);
                
            }
        }
    }

}
