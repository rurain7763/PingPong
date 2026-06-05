using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class AppSystem : MonoBehaviour
{
    public virtual void OnAttach(AppManager appManager) { }
    public virtual void OnDetach() { }
    public virtual Type[] GetDependecySystemTypes() { return Array.Empty<Type>(); }
}

public class AppManager : SingletonBehaviour<AppManager>
{
    private Dictionary<Type, AppSystem> systems = new();

    protected override void Init()
    {
        base.Init();

        // NOTE: Attach all existing AppSystem components on this GameObject
        foreach (var system in GetComponents<AppSystem>())
        {
            systems[system.GetType()] = system;

            foreach (var depSysType in system.GetDependecySystemTypes())
            {
                if (!systems.ContainsKey(depSysType))
                {
                    AttachSystem(depSysType);
                }
            }

            system.OnAttach(this);
        }
    }

    public T AttachSystem<T>() where T : AppSystem
    {
        return AttachSystem(typeof(T)) as T;
    }

    public AppSystem AttachSystem(Type type)
    {
        if (!type.IsSubclassOf(typeof(AppSystem)))
        {
            throw new ArgumentException($"Type {type} is not a subclass of AppSystem");
        }

        if (systems.TryGetValue(type, out var existingSystem))
        {
            return existingSystem;
        }

        AppSystem system = gameObject.AddComponent(type) as AppSystem;
        systems[type] = system;

        foreach (var depSysType in system.GetDependecySystemTypes())
        {
            if (!systems.ContainsKey(depSysType))
            {
                AttachSystem(depSysType);
            }
        }

        system.OnAttach(this);

        return system;
    }

    public void DetachSystem<T>() where T : AppSystem
    {
        System.Type type = typeof(T);
        if (systems.TryGetValue(type, out var system))
        {
            system.OnDetach();
            Destroy(system);
            systems.Remove(type);
        }
    }

    public T GetSystem<T>() where T : AppSystem
    {
        System.Type type = typeof(T);
        if (systems.ContainsKey(type))
        {
            return systems[type] as T;
        }
        return null;
    }

    public bool HasSystem<T>() where T : AppSystem
    {
        System.Type type = typeof(T);
        return systems.ContainsKey(type);
    }
}
