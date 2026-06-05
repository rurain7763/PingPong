using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public abstract class AppDataTable
{
    public abstract bool IsValid();
    public virtual async Task<bool> IsValidAsync() => await Task.FromResult(IsValid());
    public abstract void Update();
    public virtual async Task UpdateAsync() => await Task.Run(() => Update());
    public abstract void Clear();
}

public class AppDataSystem : AppSystem
{
    private Dictionary<Type, AppDataTable> tables = new();

    public T AddTable<T>(params object[] args) where T : AppDataTable, new()
    {
        Type type = typeof(T);

        if (tables.TryGetValue(type, out var existingTable))
        {
            return existingTable as T;
        }

        T table = Activator.CreateInstance(typeof(T), args) as T;
        tables[type] = table;

        return table;
    }

    public void RemoveTable<T>() where T : AppDataTable
    {
        Type type = typeof(T);
        if (tables.TryGetValue(type, out var table))
        {
            table.Clear();
            tables.Remove(type);
        }
    }

    public T GetTable<T>() where T : AppDataTable
    {
        Type type = typeof(T);
        if (tables.TryGetValue(type, out var table))
        {
            return table as T;
        }
        return null;
    }

    public void UpdateTables(params Type[] types)
    {
        for (int i = 0; i < types.Length; i++)
        {
            if (!tables.TryGetValue(types[i], out var table))
            {
                continue;
            }

            if (!table.IsValid())
            {
                table.Update();
            }
        }
    }

    public async Task UpdateTablesAsync(params Type[] types)
    {
        for (int i = 0; i < types.Length; i++)
        {
            if (!tables.TryGetValue(types[i], out var table))
            {
                continue;
            }

            try
            {
                bool isValid = await table.IsValidAsync();
                if (!isValid)
                {
                    await table.UpdateAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"AppDataSystem::UpdateTables Exception: {ex}");
            }
        }
    }
}