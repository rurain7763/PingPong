using System;
using UnityEngine.UI;

public class EquipmentInfoUI : PopupUI
{
    [Reference("Popup/Group_Top")] public ItemSlot itemSlot;
    [Reference("Popup/Scroll View/Viewport/Content")] public BonusValueSlotPool statModifierSlotPool;
    [Reference("Popup/Button_Close")] public Button closeButton;
    [Reference("Popup/Button_Equip")] public Button equipButton;

    void Awake()
    {
        closeButton.onClick.AddListener(CloseThis);
    }

    public void SetEquipment(Equipment equipment)
    {
        itemSlot.SetItem(equipment);

        statModifierSlotPool.ReleaseAllObjects();
        foreach (var value in equipment.BonusValues)
        {
            BonusValueSlot slot = statModifierSlotPool.GetObject();
            slot.SetBonusValue(value);
        }
    }

    public void SetOnClickEquip(Action onClick)
    {
        equipButton.onClick.RemoveAllListeners();
        equipButton.onClick.AddListener(() =>
        {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }
}