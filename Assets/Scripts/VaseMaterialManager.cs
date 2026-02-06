using System.Collections.Generic;
using UnityEngine;
using static CarryItem;

public class VaseMaterialManager : MonoBehaviour
{
    public enum Pattern
    {
        Zigzag,
        Spiral,
        Stars,
        Stripes,
    }

    public enum ColorType
    {
        Red,
        Blue,
        Green,
        Yellow,
        Purple,
        Orange,
    }

    Color ColorFromType(ColorType type)
    {
        return type switch
        {
            ColorType.Red => Red,
            ColorType.Blue => Blue,
            ColorType.Green => Green,
            ColorType.Yellow => Yellow,
            ColorType.Purple => Purple,
            ColorType.Orange => Orange,
            _ => Color.white
        };
    }

    [SerializeField] private Color Red, Blue, Green, Yellow, Purple, Orange;

    private void Awake()
    {
        AssignPatternsAndColors();
    }

    void AssignPatternsAndColors()
    {
        CarryItem[] carryItems = Object.FindObjectsByType<CarryItem>(FindObjectsSortMode.None);

        var combos = BuildCombinations();
        Shuffle(combos);

        for (int i = 0; i < carryItems.Length; i++)
        {
            var combo = combos[i];

            carryItems[i].ApplyPatternAndColor(combo.pattern, ColorFromType(combo.color));
        }
    }

    private List<(Pattern pattern, ColorType color)> BuildCombinations()
    {
        var list = new List<(Pattern, ColorType)>();

        foreach (Pattern p in System.Enum.GetValues(typeof(Pattern)))
        {
            foreach (ColorType c in System.Enum.GetValues(typeof(ColorType)))
            {
                list.Add((p, c));
            }
        }

        return list;
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
