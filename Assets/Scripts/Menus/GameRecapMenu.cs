using System.Collections;
using TMPro;
using UnityEngine;

public class GameRecapMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text mainItemsText, otherItemsText, bonusText, totalText;

    private void Awake()
    {
        mainItemsText.gameObject.SetActive(false);
        otherItemsText.gameObject.SetActive(false);
        bonusText.gameObject.SetActive(false);
        totalText.gameObject.SetActive(false);
    }
    public void ShowStats(int itemsOffList, int otherItems, int totalItemsOnList, bool bonus, int totalScore)
    {
        StartCoroutine(Present(itemsOffList, otherItems, totalItemsOnList, bonus, totalScore));
    }

    private IEnumerator Present(int itemsOffList, int otherItems, int totalItemsOnList, bool bonus, int totalScore)
    {
        mainItemsText.gameObject.SetActive(true);
        mainItemsText.text = $"Heist Items: ?/{totalItemsOnList}";
        yield return new WaitForSecondsRealtime(1.0f);
        mainItemsText.text = $"Heist Items: {itemsOffList}/{totalItemsOnList}";



        yield return new WaitForSecondsRealtime(0.5f);
        otherItemsText.gameObject.SetActive(true);
        otherItemsText.text = $"Other pieces heisted: ?";
        yield return new WaitForSecondsRealtime(1.0f);
        otherItemsText.text = $"Other pieces heisted: {otherItems}";


        yield return new WaitForSecondsRealtime(0.5f);
        bonusText.gameObject.SetActive(true);
        bonusText.text = "Bonus: ?";
        yield return new WaitForSecondsRealtime(1.0f);
        bonusText.text = bonus ? "Bonus: x2" : "Bonus: 0";

        yield return new WaitForSecondsRealtime(0.5f);
        totalText.gameObject.SetActive(true);
        totalText.text = $"Total Score: ?";
        yield return new WaitForSecondsRealtime(1.0f);
        totalText.text = $"Total Score: {totalScore}";

    }
}
