using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{   
    GameFlowManager gameFlowManager;
    [SerializeField] private TMP_Text _scoreText;
    public float _score  = 0;
    [SerializeField] private TMP_Text _timerText;
    public float _timer = 45f;
    private bool _timerRunning = false;
    [SerializeField] private TMP_Text _itemListText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameFlowManager = GameFlowManager.Instance;
        _scoreText.text = "Score: " + _score.ToString();
        _timerText.text = "Time until alarm: " + _timer.ToString();
        populateItemList();
    }

    // Update is called once per frame
    void Update()
    {  
        if(_timerRunning)
        {
            TimerUpdate();
        }
    }

    void TimerUpdate()
    {   
        if(_timer < 0)
        {
            _timer = 0;
        }
        else if (_timer <= 30)
        {
            _timerText.color = Color.red;
        }
        _timer -= Time.deltaTime;
        int minutes = Mathf.FloorToInt(_timer / 60F);
        int seconds = Mathf.FloorToInt(_timer % 60);
        _timerText.text = string.Format("Time until alarm: {0:0}:{1:00}", minutes, seconds);
    }

    public void StartTimer()
    {
        _timerRunning = true;
    }

    public void StopTimer()
    {
        if(_timerRunning)
        {
            _timerRunning = false;
        }
    }


    public void UpdateScoreText(float points)
    {
        _score = points;
        _scoreText.text = "Score: " + _score.ToString();    
    }

    private void populateItemList()
    {   
        foreach(CarryItem item in gameFlowManager.itemsToDeliver)
        {
            _itemListText.text += "- " + item.gameObject.name + " \n";
        }
    }

    public void strikeThroughItemOnList(CarryItem item)
    {
        string currentText = _itemListText.text;
        string newText = "";
        string[] lines = currentText.Split('\n');
        foreach(string line in lines)
        {
            if(line.Contains(item.gameObject.name))
            {
                newText += "<s>" + line + "</s>\n";
            }
            else
            {
                newText += line + "\n";
            }
        }
        _itemListText.text = newText;
    }

}
