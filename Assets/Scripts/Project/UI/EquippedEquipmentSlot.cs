using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ItemSlot))]
public class EquippedEquipmentSlot : MonoBehaviour
{
    [Reference("Icon_Empty")] public GameObject emptyRoot;
    [Reference("Icon_Item")] public GameObject itemRoot;
    [Reference("Button")] public Button button;

    ItemSlot itemSlot;

    Equipment equipment;

    void Awake()
    {
        itemSlot = GetComponent<ItemSlot>();
    }

    public void SetEquipment(Equipment equipment)
    {
        this.equipment = equipment;

        emptyRoot.SetActive(false);
        itemRoot.SetActive(true);
        itemSlot.SetItem(equipment);
    }

    public void SetEmpty()
    {
        emptyRoot.SetActive(true);
        itemRoot.SetActive(false);
    }

    public void SetOnClick(Action onClick)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke());
    }

    public Equipment GetEquipment()
    {
        return equipment;
    }
}