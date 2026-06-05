using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public abstract class UserDataTable
{
    public ulong UUID { get; set; } = 0;

    public virtual bool IsValid() => false;
    public virtual async Task<bool> IsValidAsync() => await Task.FromResult(IsValid());
    public virtual void Update() { }
    public virtual async Task UpdateAsync() => await Task.Run(() => Update());
    public virtual void Upload() { }
    public virtual async Task UploadAsync() => await Task.Run(() => Upload());
    public abstract void Clear();
}

public class UserDataSystem : AppSystem
{
    public ulong CurrentUUID { get; protected set; } = 0;

    private Dictionary<ulong, Dictionary<Type, UserDataTable>> tables = new();

    public T AddTable<T>(params object[] args) where T : UserDataTable, new()
    {
        return AddTable<T>(CurrentUUID, args);
    }

    public T AddTable<T>(ulong uuid, params object[] args) where T : UserDataTable, new()
    {
        if (!tables.TryGetValue(uuid, out var userTables))
        {
            userTables = new Dictionary<Type, UserDataTable>();
            tables[uuid] = userTables;
        }

        Type type = typeof(T);
        if (userTables.TryGetValue(type, out var existingTable))
        {
            return existingTable as T;
        }

        T table = Activator.CreateInstance(typeof(T), args) as T;
        table.UUID = uuid;
        userTables[type] = table;

        return table;
    }
    public void RemoveTable<T>() where T : UserDataTable
    {
        RemoveTable<T>(CurrentUUID);
    }

    public void RemoveTable<T>(ulong uuid) where T : UserDataTable
    {
        if (!tables.TryGetValue(uuid, out var userTables))
        {
            return;
        }

        Type type = typeof(T);
        if (userTables.TryGetValue(type, out var table))
        {
            table.Clear();
            userTables.Remove(type);
        }
    }

    public T GetTable<T>() where T : UserDataTable
    {
        return GetTable<T>(CurrentUUID);
    }

    public T GetTable<T>(ulong user) where T : UserDataTable
    {
        return tables[user][typeof(T)] as T;
    }

    public bool TryGetTable<T>(out T table) where T : UserDataTable
    {
        return TryGetTable<T>(CurrentUUID, out table);
    }

    public bool TryGetTable<T>(ulong uuid, out T table) where T : UserDataTable
    {
        table = null;

        if (!tables.TryGetValue(uuid, out var userTables))
        {
            return false;
        }

        Type type = typeof(T);
        if (userTables.TryGetValue(type, out var foundTable))
        {
            table = foundTable as T;
            return true;
        }

        return false;
    }

    public void UpdateTables(params Type[] types)
    {
        UpdateTables(CurrentUUID, types);
    }

    public void UpdateTables(ulong uuid, params Type[] types)
    {
        if (!tables.TryGetValue(uuid, out var userTables))
        {
            return;
        }

        for (int i = 0; i < types.Length; i++)
        {
            if (!userTables.TryGetValue(types[i], out var table))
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
        await UpdateTablesAsync(CurrentUUID, types);
    }

    public async Task UpdateTablesAsync(ulong uuid, params Type[] types)
    {
        if (!tables.TryGetValue(uuid, out var userTables))
        {
            return;
        }

        for (int i = 0; i < types.Length; i++)
        {
            if (!userTables.TryGetValue(types[i], out var table))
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
                Debug.LogError($"UserDataSystem::UpdateTables Exception: {ex}");
            }
        }
    }

    public void UploadTables(params Type[] types)
    {
        if (!tables.TryGetValue(CurrentUUID, out var userTables))
        {
            return;
        }

        for (int i = 0; i < types.Length; i++)
        {
            if (!userTables.TryGetValue(types[i], out var table))
            {
                continue;
            }

            table.Upload();
        }
    }

    public async Task UploadTablesAsync(params Type[] types)
    {
        if (!tables.TryGetValue(CurrentUUID, out var userTables))
        {
            return;
        }

        for (int i = 0; i < types.Length; i++)
        {
            if (!userTables.TryGetValue(types[i], out var table))
            {
                continue;
            }
            try
            {
                await table.UploadAsync();
            }
            catch (Exception ex)
            {
                Debug.LogError($"UserDataSystem::UploadTables Exception: {ex}");
            }
        }
    }
}