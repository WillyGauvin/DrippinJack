
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{   
    GameFlowManager gameFlowManager;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _itemListText;

    public void SetTimer(float time, bool nearEnd, bool isRunning)
    {   
        int minutes = Mathf.FloorToInt(time / 60F);
        int seconds = Mathf.FloorToInt(time % 60);

        if(nearEnd)
        {
            _timerText.color = Color.red;
        }
        _timerText.text = string.Format("Time until Alarm: {0:0}:{1:00}", minutes, seconds);
    }
    
    public void SetScore(float score)
    {
        _scoreText.text = "Score: " + score.ToString();
    }

    public void SetItemList(string text)
    {
        if(text != null)
        {
            _itemListText.text = text;
        }
    }

}
