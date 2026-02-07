using System.Collections;
using TMPro;
using UnityEngine;

public class GameRecapMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text mainItemsText, otherItemsText, brokenItemsText, bonusText, totalText;

 private void Awake()
    {
        mainItemsText.gameObject.SetActive(false);
        otherItemsText.gameObject.SetActive(false);
        brokenItemsText.gameObject.SetActive(false);
        bonusText.gameObject.SetActive(false);
        totalText.gameObject.SetActive(false);
    }
    public void ShowStats(int itemsOffList, int itemsOffListPoints, int otherItems, int otherItemsPoints, int brokenItems, int destroyedItemsPoints, int totalItemsOnList, bool bonus, int totalScore)
    {
        StartCoroutine(Present(itemsOffList, itemsOffListPoints, otherItems, otherItemsPoints, brokenItems, destroyedItemsPoints, totalItemsOnList, bonus, totalScore));
    }

    private IEnumerator Present(int itemsOffList, int itemsOffListPoints, int otherItems, int otherItemsPoints, int brokenItems, int destroyedItemsPoints, int totalItemsOnList, bool bonus, int totalScore)
    {
        mainItemsText.gameObject.SetActive(true);
        mainItemsText.text = $"Heist Items: ?/{totalItemsOnList}";
        yield return new WaitForSecondsRealtime(1.0f);
        mainItemsText.text = $"Total Heist Items Taken: {itemsOffList}/{totalItemsOnList} \n";
        yield return new WaitForSecondsRealtime(0.5f);
        mainItemsText.text += $"{itemsOffListPoints}";

        yield return new WaitForSecondsRealtime(0.5f);
        otherItemsText.gameObject.SetActive(true);
        otherItemsText.text = $"Other Pieces Taken: ?";
        yield return new WaitForSecondsRealtime(1.0f);
        otherItemsText.text = $"Other Pieces Taken: {otherItems} \n";
        yield return new WaitForSecondsRealtime(0.5f);
        otherItemsText.text += $"{otherItemsPoints}";

        yield return new WaitForSecondsRealtime(0.5f);
        brokenItemsText.gameObject.SetActive(true);
        brokenItemsText.text = "Broken Pieces: ?";
        yield return new WaitForSecondsRealtime(1.0f);
        brokenItemsText.text = $"Broken Pieces: {brokenItems} \n";
        yield return new WaitForSecondsRealtime(0.5f);
        brokenItemsText.text += $"-{destroyedItemsPoints}";

        yield return new WaitForSecondsRealtime(0.5f);
        bonusText.gameObject.SetActive(true);
        bonusText.text = "Heist List Achieved Bonus: ?";
        yield return new WaitForSecondsRealtime(1.0f);
        bonusText.text = bonus ? "Bonus: x2" : "Bonus: 0";

        yield return new WaitForSecondsRealtime(0.5f);
        totalText.gameObject.SetActive(true);
        totalText.text = $"Total Score: ?";
        yield return new WaitForSecondsRealtime(1.0f);
        totalText.text = $"Total Score: {totalScore}";

    }
}
