using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AnimationEventHandler
{
    public string eventName;
    public UnityEngine.Events.UnityEvent events;
}

public class AnimationEventReciever : MonoBehaviour
{
    public List<AnimationEventHandler> eventHandlers = new();

    Dictionary<string, AnimationEventHandler> eventDic = new();

    public event Action<string> OnEventTriggered;

    void Awake()
    {
        eventDic = new Dictionary<string, AnimationEventHandler>();
        foreach (var animEvent in eventHandlers)
        {
            eventDic[animEvent.eventName] = animEvent;
        }
    }

    public void RegisterEventHandler(string eventName, UnityEngine.Events.UnityAction unityEvent)
    {
        if (eventDic.TryGetValue(eventName, out var animEvent))
        {
            animEvent.events.AddListener(unityEvent);
        }
        else
        {
            AnimationEventHandler newHandler = new AnimationEventHandler
            {
                eventName = eventName,
                events = new UnityEngine.Events.UnityEvent()
            };

            newHandler.events.AddListener(unityEvent);
            eventDic[eventName] = newHandler;
            eventHandlers.Add(newHandler);
        }
    }

    public void NotifyEvent(string eventName)
    {
        bool handled = false;

        if (eventDic.TryGetValue(eventName, out var animEvent))
        {
            animEvent.events.Invoke();
            handled = true;
        }
        
        if (OnEventTriggered != null)
        {
            OnEventTriggered.Invoke(eventName);
            handled = true;
        }
        
        if (!handled)
        {
            Logger.Warn($"AnimationEventReciever: No event handler found for event '{eventName}'");
        }
    }
}