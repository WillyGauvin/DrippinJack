using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class testSceneButton : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private Button button;

    private string sceneName;
    public void Init(string scene)
    {
        sceneName = scene;
        if (SceneExistsInBuild(sceneName))
        {
            button.interactable = true;
            button.onClick.AddListener(OnClick);
            text.text = sceneName;
        }
        else
        {
            button.interactable = false;
            text.text = $"{sceneName} does not exist in build profile";
        }
    }
    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        SceneManager.LoadScene(sceneName);
    }

    private bool SceneExistsInBuild(string sceneName)
    {
        int sceneCount = SceneManager.sceneCountInBuildSettings;

        for (int i = 0; i < sceneCount; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);

            if (string.Equals(name, sceneName, System.StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
