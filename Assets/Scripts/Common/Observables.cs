using System;
using System.Collections.Generic;

public class ObservableValue<T>
{
    private T value;
    public T Value
    {
        get => value;
        set
        {
            if (!EqualityComparer<T>.Default.Equals(this.value, value))
            {
                this.value = value;
                OnValueChanged?.Invoke(value);
            }
        }
    }

    public event Action<T> OnValueChanged;

    public ObservableValue(T initialValue = default)
    {
        value = initialValue;
    }
}

public class ObservableList<T>
{
    private List<T> items = new List<T>();

    public event Action<List<T>> OnListChanged;

    public void Add(T item)
    {
        items.Add(item);
        OnListChanged?.Invoke(new List<T>(items));
    }

    public void Remove(T item)
    {
        if (items.Remove(item))
        {
            OnListChanged?.Invoke(new List<T>(items));
        }
    }

    public void Clear()
    {
        items.Clear();
        OnListChanged?.Invoke(new List<T>(items));
    }

    public List<T> GetItems()
    {
        return new List<T>(items);
    }
}