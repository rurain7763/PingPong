using DG.Tweening;
using Gpm.Ui;
using Spine.Unity;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroEquipmentUI : PopupUI
{
    [Reference("Group_Left/Equip_Left/Equip_Slot_Weapon")] public EquippedEquipmentSlot weaponSlot;
    [Reference("Group_Left/Equip_Left/Equip_Slot_Armor")] public EquippedEquipmentSlot armorSlot;
    [Reference("Group_Left/Equip_Left/Equip_Slot_Boots")] public EquippedEquipmentSlot bootsSlot;
    [Reference("Group_Left/Equip_Right/Equip_Slot_Hat")] public EquippedEquipmentSlot hatSlot;
    [Reference("Group_Left/Equip_Right/Equip_Slot_Shield")] public EquippedEquipmentSlot shieldSlot;
    [Reference("Group_Left/Equip_Right/Equip_Slot_Accessory")] public EquippedEquipmentSlot accessorySlot;

    [Reference("Group_Left/Character/Skeleton_Hero")] public SkeletonGraphic heroSkeletonGraphic;
    [Reference("Group_Left/Character/Text_Name")] public TextMeshProUGUI heroNameText;

    [Reference("Stats/HpStat")] public StatSlot hpStatSlot;
    [Reference("Stats/StrStat")] public StatSlot strengthStatSlot;
    [Reference("Stats/CriticalRateStat")] public StatSlot critRateStatSlot;
    [Reference("Stats/SpeedStat")] public StatSlot speedStatSlot;

    [Reference("Group_Right/ScrollRect")] public InfiniteScroll equipmentListScroll;
    [Reference("Top/Button_Back")] public Button backButton;

    ItemScrollItemSlot selectedItemSlot;

    CharacterData characterData;
    UserHeroData heroData;
    StatSystem statSystem;

    Action<Equipment> onClickEquip;

    void Awake()
    {
        backButton.onClick.AddListener(() => {
            PingPong.Instance.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            CloseThis();
        });
    }

    public override void OnOpen(Transform parent)
    {
        base.OnOpen(parent);

        SetEquipmentListScroll();
    }

    void SetEquipmentListScroll()
    {
        equipmentListScroll.Clear();

        var maxEquipmentInventorySize = PP.AppDataSys.GetTable<ConstantsDataTable>().MaxEquipmentInventorySize;
        var equipmentDatas = PP.UserDataSys.GetTable<UserInventoryDataTable>().Equipments;
        for (int i = 0; i < maxEquipmentInventorySize; i++)
        {
            ItemScrollItemSlotData data = new ItemScrollItemSlotData();

            if (i < equipmentDatas.Count)
            {
                data.Item = equipmentDatas[i];
            }

            data.OnClick = (itemSlot) =>
            {
                if (selectedItemSlot != null)
                {
                    selectedItemSlot.SetFocus(false);
                }

                selectedItemSlot = itemSlot;
                selectedItemSlot.SetFocus(true);

                Equipment equipment = itemSlot.GetItem() as Equipment;

                var equipmentInfoUI = PP.UISys.OpenPopup<EquipmentInfoUI>();
                equipmentInfoUI.SetEquipment(equipment);
                equipmentInfoUI.SetOnClickEquip(() => {
                    onClickEquip?.Invoke(equipment);
                    equipmentInfoUI.CloseThis();
                    Refresh();
                });
            };

            equipmentListScroll.InsertData(data);
        }
    }

    public void SetHero(CharacterData characterData, UserHeroData heroData)
    {
        this.characterData = characterData;
        this.heroData = heroData;

        SetHeroGraphicsInfo();
        SetEquippedEquipment();
        SetHeroStats();
    }

    void SetHeroGraphicsInfo()
    {
        if (PP.ResourcesSys.TryGetResource(Local.GetCharacterSkeletonData(characterData.ID), out SkeletonDataAsset skeletonData))
        {
            heroSkeletonGraphic.skeletonDataAsset = skeletonData;
            heroSkeletonGraphic.initialSkinName = "S00"; // TODO: Set skin based on heroData later
            heroSkeletonGraphic.Initialize(true);
            heroSkeletonGraphic.MatchRectTransformWithBounds();
            heroSkeletonGraphic.transform.localScale = new Vector3(2.25f, 2.25f, 1f);
            heroSkeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);
        }

        heroNameText.text = characterData.Name;
    }

    void SetEquippedEquipment()
    {
        var inventoryDataTable = PP.UserDataSys.GetTable<UserInventoryDataTable>();

        Action<EquippedEquipmentSlot, EquipmentSlot> setEquipmentSlot = (itemSlot, equipmentSlot) =>
        {
            if (heroData.IsEquipmentEquipped(equipmentSlot))
            {
                var serialNumber = heroData.GetEquippedEquipmentSerialNumber(equipmentSlot);
                if (inventoryDataTable.TryGetEquipmentBySerialNumber(serialNumber, out var equippedEquipment))
                {
                    itemSlot.SetEquipment(equippedEquipment);
                }
                else
                {
                    itemSlot.SetEmpty();
                }
            }
            else
            {
                itemSlot.SetEmpty();
            }
        };

        setEquipmentSlot(weaponSlot, EquipmentSlot.Weapon);
        setEquipmentSlot(armorSlot, EquipmentSlot.Armor);
        setEquipmentSlot(bootsSlot, EquipmentSlot.Boots);
        setEquipmentSlot(hatSlot, EquipmentSlot.Hat);
        setEquipmentSlot(shieldSlot, EquipmentSlot.Shield);
        setEquipmentSlot(accessorySlot, EquipmentSlot.Accessory);
    }

    void SetHeroStats()
    {
        statSystem = new StatSystem();

        var hpStat = statSystem.AddStat<HpStat>();
        hpStat.BaseValue = characterData.Hp;

        var strStat = statSystem.AddStat<StrStat>();
        strStat.BaseValue = characterData.Strength;

        var crStat = statSystem.AddStat<CriticalRateStat>();
        crStat.BaseValue = characterData.CriticalRate;

        var spStat = statSystem.AddStat<SpeedStat>();
        spStat.BaseValue = characterData.Speed;

        weaponSlot.GetEquipment()?.Equip(statSystem);
        armorSlot.GetEquipment()?.Equip(statSystem);
        bootsSlot.GetEquipment()?.Equip(statSystem);
        hatSlot.GetEquipment()?.Equip(statSystem);
        shieldSlot.GetEquipment()?.Equip(statSystem);
        accessorySlot.GetEquipment()?.Equip(statSystem);

        hpStatSlot.SetStat(hpStat);
        strengthStatSlot.SetStat(strStat);
        critRateStatSlot.SetStat(crStat);
        speedStatSlot.SetStat(spStat);
    }

    public void SetOnClickEquip(Action<CharacterData, UserHeroData, Equipment> onClick)
    {
        onClickEquip = (equipment) =>
        {
            heroSkeletonGraphic.AnimationState.SetAnimation(0, "Win", true);
            heroSkeletonGraphic.AnimationState.AddAnimation(0, "Idle", true, 1.3f);

            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Equip));

            onClick.Invoke(characterData, heroData, equipment);
        };
    }

    public void Refresh()
    {
        SetEquippedEquipment();
        SetHeroStats();
        SetEquipmentListScroll();
    }
}