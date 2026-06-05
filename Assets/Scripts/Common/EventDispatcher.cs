using System.Collections.Generic;

public interface IEventRegistry
{
    void UnRegister(ulong listenId);
    void PollEvents();
    bool HasListeners();
}

public class EventResitry<T> : IEventRegistry
{
    private readonly Queue<T> eventQueue = new();
    private readonly Queue<(ulong listenId, T evn)> eventQueueToListener = new();
    private readonly Dictionary<ulong, System.Action<T>> listeners = new();

    public void Register(ulong listenId, System.Action<T> callback)
    {
        if (!listeners.ContainsKey(listenId))
        {
            listeners.Add(listenId, callback);
        }
    }

    public void UnRegister(ulong listenId)
    {
        if (listeners.ContainsKey(listenId))
        {
            listeners.Remove(listenId);
        }
    }

    public void DispatchEvent(T evn)
    {
        eventQueue.Enqueue(evn);
    }

    public void DispatchEventToListener(ulong listenId, T evn)
    {
        eventQueueToListener.Enqueue((listenId, evn));
    }

    public void PollEvents()
    {
        while (eventQueue.Count > 0)
        {
            var evn = eventQueue.Dequeue();
            foreach (var listener in listeners.Values)
            {
                listener.Invoke(evn);
            }
        }

        while (eventQueueToListener.Count > 0)
        {
            var (listenId, evn) = eventQueueToListener.Dequeue();
            if (listeners.TryGetValue(listenId, out var listener))
            {
                listener.Invoke(evn);
            }
        }
    }

    public bool HasListeners() => listeners.Count > 0;
}

public class EventDispatcher
{
    private readonly Dictionary<System.Type, IEventRegistry> eventRegistries = new();

    public void Register<T>(ulong listenId, System.Action<T> callback)
    {
        var type = typeof(T);

        if (!eventRegistries.TryGetValue(type, out var registry))
        {
            registry = new EventResitry<T>();
            eventRegistries.Add(type, registry);
        }

        (registry as EventResitry<T>).Register(listenId, callback);
    }

    public void Unregister<T>(ulong listenId)
    {
        var type = typeof(T);
        if (eventRegistries.TryGetValue(type, out var registry))
        {
            registry.UnRegister(listenId);
            if (!registry.HasListeners())
            {
                eventRegistries.Remove(type);
            }
        }
    }

    public void UnregisterAll(ulong listenId)
    {
        var toRemove = new List<System.Type>();
        foreach (var (type, registry) in eventRegistries)
        {
            registry.UnRegister(listenId);
            if (!registry.HasListeners())
            {
                toRemove.Add(type);
            }
        }

        foreach (var type in toRemove)
        {
            eventRegistries.Remove(type);
        }
    }

    public void DispatchEvent<T>(T evn)
    {
        var type = typeof(T);
        if (eventRegistries.TryGetValue(type, out var registry))
        {
            (registry as EventResitry<T>).DispatchEvent(evn);
        }
    }

    public void DispatchEventToListener<T>(ulong listenId, T evn)
    {
        var type = typeof(T);
        if (eventRegistries.TryGetValue(type, out var registry))
        {
            (registry as EventResitry<T>).DispatchEventToListener(listenId, evn);
        }
    }

    public void PollEvents()
    {
        foreach (var registry in eventRegistries.Values)
        {
            registry.PollEvents();
        }
    }
}