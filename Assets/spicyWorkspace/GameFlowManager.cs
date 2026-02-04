using System.Collections.Generic;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{   
    public UIManager uiManager;

    public static GameFlowManager Instance;
    public bool isGameOver = false;
    public bool isGameWon = false;
    public bool isGameStarted = false;
    public float totalPoints ;

    public List<CarryItem> itemsToDeliver = new ();
    public List<CarryItem> deliveredItems = new ();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    

        foreach (var item in Object.FindObjectsByType<CarryItem>(FindObjectsSortMode.None))
        {
            if (item.heistItem)
                itemsToDeliver.Add(item);
        }

        if (Instance == null)
            Instance = this;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnregisterItem(CarryItem item)
    {   
        if(deliveredItems.Contains(item)) return;
        deliveredItems.Add(item);
        float earnedPoints;
        
        if(itemsToDeliver.Contains(item)){
            itemsToDeliver.Remove(item);
            earnedPoints = item.points * 5;
            uiManager.strikeThroughItemOnList(item);   
            
        }
        else
        {
            earnedPoints = item.points;
        }

        if(item.isBroken) return;
        totalPoints += earnedPoints;
        uiManager.UpdateScoreText(totalPoints);
            
        
    }

    



}
