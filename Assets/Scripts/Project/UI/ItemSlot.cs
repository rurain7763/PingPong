using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [Reference("Slot_Item/Item")] public Image itemIconImage;
    [Reference("Slot_Item/Image_Frame_Rarity")] public Image itemRarityFrameImage;
    [Reference("Slot_Item/Text_Rarity")] public TextMeshProUGUI itemRarityText;
    [Reference("Slot_Item/Text_Name")] public TextMeshProUGUI itemNameText;

    public void SetItem(Item item)
    {
        if (itemIconImage != null && PP.ResourcesSys.TryGetSprite(Local.GetItemIconPath(item.Id), out Sprite itemIcon))
        {
            itemIconImage.sprite = itemIcon;
        }

        if (itemRarityFrameImage != null && PP.ResourcesSys.TryGetSprite(Local.GetItemFramePath((Rarity)item.Rarity), out Sprite itemFrameSpr))
        {
            itemRarityFrameImage.sprite = itemFrameSpr;
        }

        if (itemNameText != null)
        {
            itemNameText.text = item.Name;
        }

        if (item is Equipment equipment)
        {
            SetItem(equipment);
        }
    }

    void SetItem(Equipment equipment)
    {
        if (itemRarityText != null)
        {
            itemRarityText.text = Local.GetRarityName((Rarity)equipment.Rarity);
            itemRarityText.color = Local.GetRarityColor((Rarity)equipment.Rarity);
        }
    }
}