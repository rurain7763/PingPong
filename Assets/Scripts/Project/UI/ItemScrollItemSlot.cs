using Gpm.Ui;
using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemScrollItemSlotData : InfiniteScrollData
{
    public Item Item;
    public Action<ItemScrollItemSlot> OnClick;
}

[RequireComponent(typeof(ItemSlot))]
public class ItemScrollItemSlot : InfiniteScrollItem
{
    [Reference("Slot_Empty")] public GameObject emptySlotObject;
    [Reference("Root_SlotItem")] public GameObject slotItemObject;
    [Reference("Root_SlotItem/Button")] public Button button;
    [Reference("Root_SlotItem/Image_Focus")] public Image focusImage;

    ItemSlot itemSlot;

    ItemScrollItemSlotData data;

    Action<ItemScrollItemSlot> onClick;

    void Awake()
    {
        itemSlot = GetComponent<ItemSlot>();

        button.onClick.AddListener(OnClick);

        SetFocus(false);
    }

    public override void UpdateData(InfiniteScrollData scrollData)
    {
        data = scrollData as ItemScrollItemSlotData;
        if (data == null)
        {
            Logger.Warn("ItemScrollItemSlot UpdateData fail, data is not ItemScrollItemSlotData");
            return;
        }

        if (data.Item == null)
        {
            emptySlotObject.SetActive(true);
            slotItemObject.SetActive(false);
        }
        else
        {
            itemSlot.SetItem(data.Item);

            emptySlotObject.SetActive(false);
            slotItemObject.SetActive(true);
        }

        onClick = data.OnClick;
    }

    public void SetFocus(bool isFocused)
    {
        focusImage.enabled = isFocused;
    }

    public void OnClick()
    {
        onClick?.Invoke(this);
        PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
    }

    public Item GetItem()
    {
        return data.Item;
    }
}