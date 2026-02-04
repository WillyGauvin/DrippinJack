using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private GameObject tutorialMenu;
    [SerializeField] private Button previous, skip, next;
    [SerializeField] private TMP_Text nextText;

    [SerializeField] private Image tutorialImage;
    [SerializeField] private Sprite[] tutorialImages;
    private int currentPage;

    private void Start()
    {
        TimeManager.Instance.SetTarget(0.0f, 0.0f, TimeManager.TimeType.Tutorial);
        currentPage = 0;
        tutorialImage.sprite = tutorialImages[currentPage];
        tutorialMenu.SetActive(true);
        OnPageChange();
    }

    private void OnEnable()
    {
        previous.onClick.AddListener(OnPrevious);
        skip.onClick.AddListener(EndTutorial);
        next.onClick.AddListener(OnNext);
    }

    private void OnDisable()
    {
        previous.onClick.RemoveListener(OnPrevious);
        skip.onClick.RemoveListener(EndTutorial);
        next.onClick.RemoveListener(OnNext);
    }

    private void OnNext()
    {
        if (currentPage + 1 < tutorialImages.Length)
        {
            currentPage++;
            OnPageChange();
        }
        else
        {
            EndTutorial();
        }
    }

    private void OnPrevious()
    {
        if (currentPage - 1 < 0) return;

        currentPage--;

        OnPageChange();

    }

    private void OnPageChange()
    {
        tutorialImage.sprite = tutorialImages[currentPage];

        previous.interactable = currentPage != 0;
        
        if (currentPage == tutorialImages.Length - 1)
        {
            nextText.text = "Start!";
        }
        else
        {
            nextText.text = "Next";
        }
    }

    private void EndTutorial()
    {
        tutorialMenu.SetActive(false);
        TimeManager.Instance.SetTarget(1.0f, 0.0f, TimeManager.TimeType.Tutorial);
    }
}
