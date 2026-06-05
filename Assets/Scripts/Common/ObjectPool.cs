using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class ObjectPool<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] string poolName = "ObjectPool";
    [SerializeField] Transform parentTransform;
    [SerializeField] T prefab;
    [SerializeField] int initialSize = 10;
    [SerializeField] bool dynamicGrowth = true;

    readonly HashSet<T> objects = new();
    readonly Queue<T> pool = new();

    public Transform ParentTransform { get => parentTransform; set => parentTransform = value; }

    public void Initialize()
    {
        if (parentTransform == null)
        {
            parentTransform = transform;
        }

        for (int i = 0; i < initialSize; i++)
        {
            CreateObject();
        }
    }

    public void Cleanup()
    {
        foreach (var obj in objects)
        {
            if (obj != null && obj.gameObject != null)
            {
                OnDestroyObject(obj);
                Destroy(obj.gameObject);
            }
        }

        objects.Clear();
        pool.Clear();
    }

    void CreateObject()
    {
        T obj = Instantiate(prefab, parentTransform);
        obj.gameObject.SetActive(false);

        objects.Add(obj);
        pool.Enqueue(obj);

        OnCreateObject(obj);
    }

    public T GetObject()
    {
        if (pool.Count == 0)
        {
            if (dynamicGrowth)
            {
                CreateObject();
            }
            else
            {
                Logger.Warn($"[{poolName}] Pool is empty and dynamic growth is disabled.");
                return null;
            }
        }

        T obj = pool.Dequeue();
        obj.gameObject.SetActive(true);
        OnGetObject(obj);

        return obj;
    }

    public void ReleaseObject(T obj)
    {
        if (!objects.Contains(obj))
        {
            Logger.Warn($"[{poolName}] Trying to release an object that is not managed by this pool.");
            return;
        }

        OnReleaseObject(obj);
        obj.gameObject.SetActive(false);

        pool.Enqueue(obj);
    }

    public void DestroyObject(T obj)
    {
        if (!objects.Contains(obj))
        {
            Logger.Warn($"[{poolName}] Trying to destroy an object that is not managed by this pool.");
            return;
        }

        OnDestroyObject(obj);
        objects.Remove(obj);

        Destroy(obj.gameObject);
    }

    public void ResetToInitialSize(bool force = false)
    {
        while (objects.Count > initialSize)
        {
            T obj = null;
            if (pool.Count > 0)
            {
                obj = pool.Dequeue();
            }
            else
            {
                foreach (var o in objects)
                {
                    if (o.gameObject.activeSelf == false)
                    {
                        obj = o;
                        break;
                    }
                }

                if (obj == null && force)
                {
                    obj = objects.Last();
                }
            }
            if (obj != null)
            {
                DestroyObject(obj);
            }
            else
            {
                Logger.Warn($"[{poolName}] Cannot reduce pool size further; all objects are in use.");
                break;
            }
        }
    }

    public void ReleaseAllObjects()
    {
        pool.Clear();

        foreach (var obj in objects)
        {
            OnReleaseObject(obj);
            obj.gameObject.SetActive(false);

            pool.Enqueue(obj);
        }
    }

    virtual protected void OnCreateObject(T obj) { }
    virtual protected void OnGetObject(T obj) { }
    virtual protected void OnReleaseObject(T obj) { }
    virtual protected void OnDestroyObject(T obj) { }
}