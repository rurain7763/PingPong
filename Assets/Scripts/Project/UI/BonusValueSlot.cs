using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BonusValueSlot : MonoBehaviour
{
    [Reference("Image_Icon")] public Image statIconImage;
    [Reference("Text_Name")] public TextMeshProUGUI statNameText;
    [Reference("Text_Value")] public TextMeshProUGUI modifierValueText;

    public void SetBonusValue(BonusValue bonusValue)
    {
        if (PP.ResourcesSys.TryGetSprite(Local.GetStatIconPath(bonusValue.StatType), out Sprite statIcon))
        {
            statIconImage.sprite = statIcon;
        }

        statNameText.text = Local.GetStatName(bonusValue.StatType);

        if (bonusValue.Modifier is AddStatModifier)
        {
            modifierValueText.text = $"{bonusValue.Modifier.Value:F1}";
        }
        else if (bonusValue.Modifier is TotalMultStatModifier || bonusValue.Modifier is MultStatModifier)
        {
            modifierValueText.text = $"{bonusValue.Modifier.Value * 100f:F1}%";
        }
    }
}