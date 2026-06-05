using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputSystem : AppSystem
{
    static readonly float doubleClickThreshold = 0.3f;

    float lastClickTime;

    public event Action OnDubleClicked;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            float timeSinceLastClick = Time.time - lastClickTime;
            if (timeSinceLastClick <= doubleClickThreshold)
            {
                OnDubleClicked?.Invoke();
            }

            lastClickTime = Time.time;
        }
    }
}