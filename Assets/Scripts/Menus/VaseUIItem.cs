using UnityEngine;
using UnityEngine.UI;
public class VaseUIItem : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private GameObject broken;
    [SerializeField] private GameObject delivered;

    public Sprite sprite
    {
        get { return image.sprite; }
        set { image.sprite = value; }
    }
    public Color color
    {
        get { return image.color; }
        set { image.color = value; }
    }

    private bool isBroken;
    private bool isDelivered;
    

    public bool IsBroken
    {
        get { return isBroken; }
        set
        {
            if (value != isBroken)
            {
                isBroken = value;
                broken.SetActive(isBroken);
            }
        }
    }

    public bool IsDelivered
    {
        get { return isDelivered; }
        set
        {
            if (value != isDelivered)
            {
                isDelivered = value;
                delivered.SetActive(isDelivered);
            }
        }
    }

    private void Awake()
    {
        broken.SetActive(false);
        delivered.SetActive(false);
    }
}
