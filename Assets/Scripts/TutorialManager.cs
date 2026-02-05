using System.Collections;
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

    private void Awake()
    {
        previous.interactable = false;
    }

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
        StartCountdown();
    }

    [SerializeField] private GameObject countDownPanel;
    [SerializeField] private Image countdownImage;
    [SerializeField] private TMP_Text countdownText;
    private void StartCountdown()
    {
        StartCoroutine(CountDown());
    }   

    private IEnumerator CountDown()
    {
        countDownPanel.SetActive(true);

        countdownText.text = "Ready?";
        yield return new WaitForSecondsRealtime(1.0f);
        countdownText.text = "3";
        yield return new WaitForSecondsRealtime(1.0f);
        countdownText.text = "2";
        yield return new WaitForSecondsRealtime(1.0f);
        countdownText.text = "1";

        float fadeDuration = 1.0f;
        float elapsed = 0f;

        Color color = countdownImage.color;
        float startingAlpha = color.a;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(startingAlpha, 0f, elapsed / fadeDuration);
            countdownImage.color = color;
            yield return null;
        }

        countdownText.text = "STEAL";

        TimeManager.Instance.SetTarget(1.0f, 0.0f, TimeManager.TimeType.Tutorial);

        GameFlowManager.Instance.StartGame();

        yield return new WaitForSecondsRealtime(1.0f);

        countDownPanel.SetActive(false);
    }
}
