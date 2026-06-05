using UnityEngine;
using UnityEngine.Events;

public class VFX : MonoBehaviour
{
    [SerializeField, Reference()] private ParticleSystem[] particleSystems;
    [SerializeField] private bool autoDestroy = true;

    public UnityEvent OnSpawn;
    public UnityEvent OnDestroyed;

    public void Init()
    {
        SetAutoDestroy(autoDestroy);

        OnSpawn?.Invoke();
    }

    public void SetAutoDestroy(bool autoDestroy)
    {
        if (autoDestroy)
        {
            for (int i = 0; i < particleSystems.Length; i++)
            {
                var ps = particleSystems[i];
                var main = ps.main;
                if (main.loop)
                {
                    autoDestroy = false;
                    break;
                }
            }
        }

        this.autoDestroy = autoDestroy;
    }

    private void Update()
    {
        if (!autoDestroy)
        {
            return;
        }

        bool allStopped = true;
        for (int i = 0; i < particleSystems.Length; i++)
        {
            if (particleSystems[i].IsAlive())
            {
                allStopped = false;
                break;
            }
        }

        if (allStopped)
        {
            DestroySelf();
        }
    }

    public void DestroySelf()
    {
        OnDestroyed?.Invoke();
        Destroy(gameObject);
    }
}
