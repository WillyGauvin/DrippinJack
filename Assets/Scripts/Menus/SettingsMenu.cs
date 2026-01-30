using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Button backButton;

    private void OnEnable()
    {
        backButton.onClick.AddListener(OnBack);
    }
    private void OnDisable()
    {
        backButton.onClick.RemoveListener(OnBack);
    }

    private void OnBack()
    {
        gameObject.SetActive(false);
    }
}
