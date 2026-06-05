using System;
using System.Collections.Generic;
using UnityEngine;

public class VFXSystem : AppSystem
{
    private List<VFX> vfxs = new();

    ResourcesSystem resourcesSystem;

    public override void OnAttach(AppManager appManager)
    {
        base.OnAttach(appManager);

        resourcesSystem = appManager.GetSystem<ResourcesSystem>();
    }

    public VFX SpawnVFX(string effectName, Transform anchor = null)
    {
        var effectPrefab = resourcesSystem.GetPrefab(effectName);
        if (effectPrefab == null)
        {
            Logger.Error($"EffectSystem: Effect prefab '{effectName}' not found.");
            return null;
        }

        var effectGo = Instantiate(effectPrefab, anchor);
        var effect = effectGo.GetComponent<VFX>();
        if (effect == null)
        {
            Logger.Error($"EffectSystem: Effect component not found on prefab '{effectName}'.");
            Destroy(effectGo);
            return null;
        }

        effect.Init();

        vfxs.Add(effect);

        return effect;
    }

    public void DestroyVFX(VFX vfx)
    {
        if (vfxs.Contains(vfx))
        {
            vfxs.Remove(vfx);
            vfx.DestroySelf();
        }
    }

    public override Type[] GetDependecySystemTypes()
    {
        return new Type[]
        {
            typeof(ResourcesSystem)
        };
    }
}