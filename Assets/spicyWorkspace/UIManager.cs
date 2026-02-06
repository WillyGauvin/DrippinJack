
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{   
    GameFlowManager gameFlowManager;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _itemListText;

    public void SetTimer(float time, bool nearEnd)
    {   
        int minutes = Mathf.FloorToInt(time / 60F);
        int seconds = Mathf.FloorToInt(time % 60);

        if(nearEnd)
        {
            _timerText.color = Color.red;
        }
        _timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
    }
    
    public void SetScore(float score)
    {
        if (_scoreText != null)
        {
            _scoreText.text = "Score: " + score.ToString();
        }
    }

    public void SetItemList(string text)
    {
        if(text != null)
        {
            _itemListText.text = text;
        }
    }

}
