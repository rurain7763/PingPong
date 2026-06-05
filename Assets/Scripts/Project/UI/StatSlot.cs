using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatSlot : MonoBehaviour
{
    [Reference("Image_Icon")] public Image statIconImage;
    [Reference("Text_Name")] public TextMeshProUGUI statNameText;
    [Reference("Text_Value")] public TextMeshProUGUI modifierValueText;

    public void SetStat(Stat stat)
    {
        Type type = stat.GetType();

        if (PP.ResourcesSys.TryGetSprite(Local.GetStatIconPath(type), out Sprite statIcon))
        {
            statIconImage.sprite = statIcon;
        }

        statNameText.text = Local.GetStatName(type);
        modifierValueText.text = stat.ToString();
    }
}