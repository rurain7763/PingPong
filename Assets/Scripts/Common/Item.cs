using System;

public abstract class Item
{
    abstract public int Id { get; }
    abstract public ulong SerialNumber { get; } 
    abstract public int Rarity { get; }
    abstract public string Name { get; }

    virtual public void OnAcquire() { }
    virtual public void OnRemove() { }
}

public interface IEquipable<T>
{
    void Equip(T user);
    void Unequip(T user);
}

public interface IConsumable<T>
{
    void Consume(T user, int amount = 1);
}

public interface IStackable
{
    int MaxStackSize { get; }
    int CurrentStackSize { get; set; }

    bool IsFullStack();
}

public class BonusValue
{
    public Type StatType;
    public StatModifier Modifier;
}
