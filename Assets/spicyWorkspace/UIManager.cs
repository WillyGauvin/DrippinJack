using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{   
    [SerializeField] private TMPro.TextMeshProUGUI _scoreText;
    private int _score  = 0;
    [SerializeField] private TMPro.TextMeshProUGUI _timerText;
    private int _timer = 0;
    [SerializeField] private TMPro.TextMeshProUGUI _itemListText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _scoreText.text = "Score: " + _score.ToString();
        _timerText.text = "Time until alarm: " + _timer.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        _timer = Mathf.CeilToInt(Time.deltaTime + _timer);
        _timerText.text = "Time until alarm: " + _timer.ToString();
    }

    public void UpdateScoreText(int points)
    {
        _score += points;
        _scoreText.text = "Score: " + _score.ToString();    
    }

}
