using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{   
    GameFlowManager gameFlowManager;
    [SerializeField] private TMP_Text _scoreText;
    private int _score  = 0;
    [SerializeField] private TMP_Text _timerText;
    public static float _timer = 45f;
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
            timerUpdate();
        }
    }

    void timerUpdate()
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

    public void startTimer()
    {
        _timerRunning = true;
    }

    public void stopTimer()
    {
        if(_timerRunning)
        {
            _timerRunning = false;
        }
    }


    public void UpdateScoreText(int points)
    {
        _score += points;
        _scoreText.text = "Score: " + _score.ToString();    
    }

    private void populateItemList()
    {   
        foreach(CarryItem item in gameFlowManager.itemsToDeliver)
        {
            _itemListText.text += "- " + item.gameObject.name + " \n";
        }
    }

}
