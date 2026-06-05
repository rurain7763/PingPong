using System;
using System.Collections.Generic;
using UnityEngine;

public enum UISortingOrder
{
    DefaultStatic = 1,
    DefaultPopup,
    BelowOverlayPopup,
    OverlayPopup,
    BelowTopMost,
    TopMost,
}

public class UISystem : AppSystem
{
    static readonly int SortingOrderFactor = 100;

    public Transform closedTransform;
    public Transform openedTransform;

    Dictionary<Type, StaticUI> staticUIs = new();

    List<StaticUI> activeStaticUIs = new();
    LinkedList<PopupUI> activePopupUIs = new();

    public PopupUI TopPopup
    {
        get
        {
            if (activePopupUIs.Count > 0)
            {
                return activePopupUIs.Last.Value;
            }
            return null;
        }
    }

    public override void OnDetach()
    {
        CloseAllPopups();
        CloseAllStatics(true);
    }

    T GetPrefabFromResources<T>() where T : BaseUI
    {
        string prefabPath = $"UI/{typeof(T).Name}";
        var prefab = Resources.Load<T>(prefabPath);
        if (!prefab)
        {
            return null;
        }
        return prefab;
    }

    int GetSortingOrderOffset(UISortingOrder sortingOrder)
    {
        return ((int)sortingOrder) * SortingOrderFactor;
    }

    int GetSortingOrderOffset(int sortingOrder)
    {
        return (sortingOrder / SortingOrderFactor) * SortingOrderFactor;
    }

    public T OpenStatic<T>() where T : StaticUI
    {
        int sortingOrder = GetSortingOrderOffset(UISortingOrder.DefaultStatic) + staticUIs.Count;

        if (staticUIs.TryGetValue(typeof(T), out var existingUI))
        {
            activeStaticUIs.Add(existingUI);
            existingUI.SortingOrder = sortingOrder;
            existingUI.OnOpen(openedTransform);

            return existingUI as T;
        }

        var prefab = GetPrefabFromResources<T>();
        if (!prefab)
        {
            Logger.Error($"UIManager::OpenStaticUI {typeof(T)} prefab not found in Resources/UI");
            return null;
        }


        var instance = Instantiate(prefab, openedTransform);
        staticUIs.Add(typeof(T), instance);
        activeStaticUIs.Add(instance);
        instance.Init(this);
        instance.SortingOrder = sortingOrder;
        instance.OnOpen(openedTransform);

        return instance;
    }

    public void CloseStatic<T>(bool destroy = true) where T : StaticUI
    {
        CloseStatic(typeof(T), destroy);
    }

    public void CloseStatic(Type type, bool destroy = true)
    {
        var active = activeStaticUIs.Find(ui => ui.GetType() == type);

        if (active != null)
        {
            int sortingOrderOffset = GetSortingOrderOffset(UISortingOrder.DefaultStatic);

            activeStaticUIs.Remove(active);
            for (int i = 0; i < activeStaticUIs.Count; i++)
            {
                var ui = activeStaticUIs[i];
                ui.SortingOrder = sortingOrderOffset + i;
            }

            active.OnClose(closedTransform);
            if (destroy)
            {
                staticUIs.Remove(type);
                Destroy(active.gameObject);
            }
        }
    }

    public void CloseAllStatics(bool destroy = true)
    {
        foreach (var ui in activeStaticUIs)
        {
            ui.OnClose(closedTransform);
        }
        activeStaticUIs.Clear();

        if (destroy)
        {
            foreach (var ui in staticUIs.Values)
            {
                Destroy(ui.gameObject);
            }
            staticUIs.Clear();
        }
    }

    public T OpenPopup<T>(UISortingOrder sortingOrder = UISortingOrder.DefaultPopup) where T : PopupUI
    {
        var prefab = GetPrefabFromResources<T>();
        if (!prefab)
        {
            Logger.Error($"UIManager::OpenPopupUI {typeof(T)} prefab not found in Resources/UI");
            return null;
        }

        T instance = Instantiate(prefab, openedTransform);

        int nextSortingOrderOffset = GetSortingOrderOffset(sortingOrder + 1);
        int expectSortingOrder = GetSortingOrderOffset(sortingOrder);
        LinkedListNode<PopupUI> insertBeforeNode = null;

        var node = activePopupUIs.First;
        while (node != null)
        {
            var popup = node.Value;

            if (popup.SortingOrder >= nextSortingOrderOffset)
            {
                insertBeforeNode = node;
                break;
            }

            if (expectSortingOrder == popup.SortingOrder)
            {
                ++expectSortingOrder;
            }

            node = node.Next;
        }

        if (insertBeforeNode != null)
        {
            activePopupUIs.AddBefore(insertBeforeNode, instance);
        }
        else
        {
            activePopupUIs.AddLast(instance);
        }

        instance.Init(this);
        instance.SortingOrder = expectSortingOrder;
        instance.OnOpen(openedTransform);

        return instance;
    }

    public List<T> GetActivePopups<T>() where T : PopupUI
    {
        List<T> result = new List<T>();
        foreach (var popup in activePopupUIs)
        {
            if (popup is T tPopup)
            {
                result.Add(tPopup);
            }
        }
        return result;
    }

    public T GetFirstActivePopup<T>() where T : PopupUI
    {
        foreach (var popup in activePopupUIs)
        {
            if (popup is T tPopup)
            {
                return tPopup;
            }
        }
        return null;
    }

    public void ClosePopup(PopupUI popup)
    {
        var node = activePopupUIs.First;

        while (node != null)
        {
            if (node.Value == popup)
            {
                int nextSortingOrderOffset = GetSortingOrderOffset(popup.SortingOrder);

                var tempNode = node.Next;
                while (tempNode != null && tempNode.Value.SortingOrder < nextSortingOrderOffset)
                {
                    --tempNode.Value.SortingOrder;
                    tempNode = tempNode.Next;
                }

                activePopupUIs.Remove(node);
                popup.OnClose(closedTransform, () => { Destroy(popup.gameObject); });

                break;
            }

            node = node.Next;
        }
    }

    public void CloseTopPopup()
    {
        if (activePopupUIs.Count == 0)
        {
            return;
        }
        var topPopup = activePopupUIs.Last.Value;
        activePopupUIs.RemoveLast();
        topPopup.OnClose(closedTransform, () => { Destroy(topPopup.gameObject); });
    }

    public void CloseAllPopups()
    {
        while (activePopupUIs.Count > 0)
        {
            CloseTopPopup();
        }
    }
}