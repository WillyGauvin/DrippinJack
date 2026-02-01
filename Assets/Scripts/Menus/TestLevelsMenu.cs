using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TestLevelsMenu : MonoBehaviour
{
    [Header("Scene List")]
    [SerializeField] private string[] sceneList;

    [Header("References")]
    [SerializeField] private Transform levelParent;
    [SerializeField] private Button backButton;
    [SerializeField] private testSceneButton buttonPrefab;

    private void Awake()
    {
        foreach(string level in sceneList)
        {
            testSceneButton newButton = GameObject.Instantiate(buttonPrefab, levelParent);
            newButton.Init(level);
        }
    }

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
