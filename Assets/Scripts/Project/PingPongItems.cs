using System.Collections.Generic;

public class Equipment : Item, IEquipable<StatSystem>
{
    public override int Id => data.ID;
    public override ulong SerialNumber => userData != null ? userData.SerialNumber : 0;
    public override int Rarity => (int)data.Rarity;
    public override string Name => data.Name;
    public EquipmentSlot Slot { get; private set; }
    public IReadOnlyList<BonusValue> BonusValues => data.BonusValues;

    EquipmentData data;
    UserEquipmentData userData;

    public Equipment(EquipmentData data)
    {
        this.data = data;
        Slot = data.Slot;
    }                               

    public Equipment(EquipmentData data, UserEquipmentData userData) 
        : this(data)
    {
        this.userData = userData;
    }

    public void Equip(StatSystem statSystem)
    {
        foreach(var bonusValue in data.BonusValues)
        {
            if (statSystem.TryGetStat(bonusValue.StatType, out Stat stat))
            {
                stat.AddModifier(bonusValue.Modifier);
            }
        }
    }

    public void Unequip(StatSystem statSystem)
    {
        foreach (var bonusValue in data.BonusValues)
        {
            if (statSystem.TryGetStat(bonusValue.StatType, out Stat stat))
            {
                stat.RemoveModifier(bonusValue.Modifier);
            }
        }
    }
}
