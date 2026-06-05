using System;
using System.Collections.Generic;
using UnityEngine;

public enum DefaultStatModiferOrder
{
    Clamp = 100,
    Mult = 200,
    CategoryTotalMult = 300,
    TotalMult = 400,
    MaxMult = 500,
    MinMult = 600,
    Add = 700,
}

public abstract class StatModifier
{
    public readonly float Value;
    public readonly int Priority;
    public readonly object Source;
    public StatModifier Next;

    public StatModifier(float value, int priority, object source = null)
    {
        Value = value;
        Priority = priority;
        Source = source;
    }

    abstract public StatModifier Calculate(ref float currentValue);
}

public class AddStatModifier : StatModifier
{
    public AddStatModifier(float value, object source = null, int priority = (int)DefaultStatModiferOrder.Add)
        : base(value, priority, source)
    {
    }

    public override StatModifier Calculate(ref float currentValue)
    {
        currentValue += Value;

        return Next;
    }
}

public class MinMultStatModifier : StatModifier
{
    public MinMultStatModifier(float value, object source = null, int priority = (int)DefaultStatModiferOrder.MinMult)
        : base(value, priority, source)
    {
    }

    public override StatModifier Calculate(ref float currentValue)
    {
        float minValue = Value;

        StatModifier iter = Next;
        while (iter is MinMultStatModifier si)
        {
            minValue = Mathf.Min(minValue, si.Value);
            iter = si.Next;
        }
        currentValue *= 1 + minValue;

        return iter;
    }
}

public class MaxMultStatModifier : StatModifier
{
    public MaxMultStatModifier(float value, object source = null, int priority = (int)DefaultStatModiferOrder.MaxMult)
        : base(value, priority, source)
    {
    }

    public override StatModifier Calculate(ref float currentValue)
    {
        float maxValue = Value;

        StatModifier iter = Next;
        while (iter is MaxMultStatModifier si)
        {
            maxValue = Mathf.Max(maxValue, si.Value);
            iter = si.Next;
        }
        currentValue *= 1 + maxValue;

        return iter;
    }
}

public class TotalMultStatModifier : StatModifier
{
    public TotalMultStatModifier(float value, object source = null, int priority = (int)DefaultStatModiferOrder.TotalMult)
        : base(value, priority, source)
    {
    }

    public override StatModifier Calculate(ref float currentValue)
    {
        float sumValue = Value;

        StatModifier iter = Next;
        while (iter is TotalMultStatModifier si)
        {
            sumValue += si.Value;
            iter = si.Next;
        }

        currentValue *= 1 + sumValue;

        return iter;
    }
}

public static class CategoryTotalMultStatModifierOffsetHolder
{
    public static int nextOffset = 0;
}

public class CategoryTotalMultStatModifier<T> : StatModifier
{
    private static int offsetOrder = -1;

    public CategoryTotalMultStatModifier(float value, object source = null)
        : base(value, (int)DefaultStatModiferOrder.CategoryTotalMult + GetOffset(), source)
    {
    }

    public override StatModifier Calculate(ref float currentValue)
    {
        float sumValue = Value;
        StatModifier iter = Next;
        while (iter is CategoryTotalMultStatModifier<T> si)
        {
            sumValue += si.Value;
            iter = si.Next;
        }
        currentValue *= 1 + sumValue;
        return iter;
    }

    private static int GetOffset()
    {
        if (offsetOrder == -1)
        {
            offsetOrder = CategoryTotalMultStatModifierOffsetHolder.nextOffset++;
        }

        return offsetOrder;
    }
}

public class MultStatModifier : StatModifier
{
    public MultStatModifier(float value, object source = null, int priority = (int)DefaultStatModiferOrder.Mult)
        : base(value, priority, source)
    {
    }

    public override StatModifier Calculate(ref float currentValue)
    {
        currentValue *= 1 + Value;
        return Next;
    }
}

public class Stat
{
    public float BaseValue
    {
        get => baseValue;
        set
        {
            baseValue = value;
            IsDirty = true;
            OnValueChanged?.Invoke();
        }
    }

    public float FinalValue
    {
        get
        {
            if (IsDirty)
            {
                CalculateFinalValue();
                IsDirty = false;
            }

            return finalValue;
        }
    }

    public bool IsDirty { get; private set; }

    public event Action OnValueChanged;

    float baseValue;
    float finalValue;

    StatModifier firstModifier;
    SortedDictionary<int, StatModifier> lastModifiers = new(new Int32Greater());

    public Stat()
    {
        BaseValue = 0;
    }

    public Stat(float baseValue)
    {
        BaseValue = baseValue;
    }

    public void AddModifier(StatModifier modifier)
    {
        if (!lastModifiers.TryGetValue(modifier.Priority, out var lastMod))
        {
            if (firstModifier == null)
            {
                firstModifier = modifier;
            }
            else
            {
                bool inserted = false;
                StatModifier prev = null;
                foreach (var (priority, last) in lastModifiers)
                {
                    if (priority < modifier.Priority)
                    {
                        if (prev == null)
                        {
                            modifier.Next = firstModifier;
                            firstModifier = modifier;
                        }
                        else
                        {
                            modifier.Next = prev.Next;
                            prev.Next = modifier;
                        }
                        inserted = true;
                        break;
                    }

                    prev = last;
                }

                if (!inserted)
                {
                    prev.Next = modifier;
                }
            }

            lastModifiers[modifier.Priority] = modifier;
        }
        else
        {
            lastMod.Next = modifier;
            lastModifiers[modifier.Priority] = modifier;
        }

        IsDirty = true;
        OnValueChanged?.Invoke();
    }

    public void RemoveModifier(StatModifier modifier)
    {
        if (firstModifier == null)
        {
            return;
        }

        StatModifier current = firstModifier;
        StatModifier previous = null;
        while (current != null)
        {
            if (current == modifier)
            {
                if (previous != null)
                {
                    previous.Next = current.Next;

                    if (lastModifiers[current.Priority] == current)
                    {
                        if (previous.Priority == current.Priority)
                        {
                            lastModifiers[current.Priority] = previous;
                        }
                        else
                        {
                            lastModifiers.Remove(current.Priority);
                        }
                    }
                }
                else
                {
                    firstModifier = current.Next;

                    if (lastModifiers[current.Priority] == current)
                    {
                        lastModifiers.Remove(current.Priority);
                    }
                }

                IsDirty = true;
                return;
            }

            previous = current;
            current = current.Next;
        }

        if (!IsDirty)
        {
            OnValueChanged?.Invoke();
        }
    }

    public void RemoveAllModifiers(Predicate<StatModifier> comparer)
    {
        if (firstModifier == null)
        {
            return;
        }

        StatModifier current = firstModifier;
        StatModifier previous = null;

        while (current != null)
        {
            if (comparer(current))
            {
                if (previous != null)
                {
                    previous.Next = current.Next;

                    if (lastModifiers[current.Priority] == current)
                    {
                        if (previous.Priority == current.Priority)
                        {
                            lastModifiers[current.Priority] = previous;
                        }
                        else
                        {
                            lastModifiers.Remove(current.Priority);
                        }
                    }
                }
                else
                {
                    firstModifier = current.Next;

                    if (lastModifiers[current.Priority] == current)
                    {
                        lastModifiers.Remove(current.Priority);
                    }
                }

                IsDirty = true;
            }
            else
            {
                previous = current;
            }

            current = current.Next;
        }

        if (IsDirty)
        {
            OnValueChanged?.Invoke();
        }
    }

    public void RemoveAllModifiersFromSource(object source)
    {
        RemoveAllModifiers((mod) => mod.Source == source);
    }

    public void ClearModifiers()
    {
        firstModifier = null;
        lastModifiers.Clear();
        IsDirty = true;
        OnValueChanged?.Invoke();
    }

    public void CalculateFinalValue()
    {
        finalValue = BaseValue;

        StatModifier current = firstModifier;
        while (current != null)
        {
            current = current.Calculate(ref finalValue);
        }
    }
}

public class StatSystem
{
    readonly Dictionary<Type, Stat> stats = new();

    public T AddStat<T>() where T : Stat
    {
        var type = typeof(T);
        if (stats.ContainsKey(type))
        {
            return stats[type] as T;
        }

        var stat = Activator.CreateInstance<T>();
        stats[type] = stat;

        return stat;
    }

    public void RemveStat<T>() where T : Stat
    {
        var type = typeof(T);
        stats.Remove(type);
    }

    public bool HasStat<T>() where T : Stat
    {
        var type = typeof(T);
        return stats.ContainsKey(type);
    }

    public T GetStat<T>() where T : Stat
    {
        return GetStat(typeof(T)) as T;
    }

    public Stat GetStat(Type type)
    {
        if (stats.TryGetValue(type, out var stat))
        {
            return stat;
        }

        return null;
    }

    public bool TryGetStat<T>(out T stat) where T : Stat
    {
        var type = typeof(T);
        if (stats.TryGetValue(type, out var baseStat))
        {
            stat = baseStat as T;
            return true;
        }

        stat = null;
        return false;
    }

    public bool TryGetStat(Type type, out Stat stat)
    {
        return stats.TryGetValue(type, out stat);
    }
}



