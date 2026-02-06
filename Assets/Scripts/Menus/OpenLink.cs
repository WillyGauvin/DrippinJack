using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class OpenLink : MonoBehaviour
{
    public string url;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Open);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Open);
    }

    public void Open()
    {
        Application.OpenURL(url);
    }
}