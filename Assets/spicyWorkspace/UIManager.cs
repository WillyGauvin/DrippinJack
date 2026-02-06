
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static VaseMaterialManager;

public class UIManager : MonoBehaviour
{   
    GameFlowManager gameFlowManager;
    [SerializeField] private TMP_Text _timerText;

    [SerializeField] private Sprite zigZagSprite, spiralSprite, starSprite, stripeSprite, defaultSprite;

    [SerializeField] private VaseUIItem[] vaseImages;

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

    public void SetItemList(List<CarryItem> toDeliver, List<CarryItem> delivered)
    {
        for (int i = 0; i < toDeliver.Count; i++)
        {
            vaseImages[i].sprite = SpriteFromType(toDeliver[i].pattern);
            vaseImages[i].color = toDeliver[i].color;
            vaseImages[i].IsDelivered = delivered.Contains(toDeliver[i]);
            vaseImages[i].IsBroken = toDeliver[i].isBroken;
        }
    }

    Sprite SpriteFromType(Pattern type)
    {
        return type switch
        {
            Pattern.Zigzag => zigZagSprite,
            Pattern.Spiral => spiralSprite,
            Pattern.Stars => starSprite,
            Pattern.Stripes => stripeSprite,
            _ => defaultSprite
        };
    }

}
