using System.Collections.Generic;
using UnityEngine;

public class ResourcesSystem : AppSystem
{
    Dictionary<string, AudioClip> audioCache = new();
    Dictionary<string, Sprite> spriteCache = new();
    Dictionary<string, GameObject> prefabCache = new();

    public override void OnAttach(AppManager appManager)
    {
        base.OnAttach(appManager);

        var settings = Instantiate(Resources.Load<ResourcesSystemSetting>("ResourcesSystemSetting"));

        LoadAllAudios(settings);
        LoadAllSprites(settings);
        LoadAllPrefab(settings);
    }

    void LoadAllAudios(ResourcesSystemSetting settings)
    {
        foreach (var clip in Resources.LoadAll<AudioClip>(settings.audioBasePath))
        {
            if (!audioCache.ContainsKey(clip.name))
            {
                audioCache.Add(clip.name, clip);
            }
        }
    }

    void LoadAllSprites(ResourcesSystemSetting settings)
    {
        foreach (var tex2D in Resources.LoadAll<Texture2D>(settings.textureBasePath))
        {
            if (!spriteCache.ContainsKey(tex2D.name))
            {
                Sprite sprite = Sprite.Create(tex2D, new Rect(0, 0, tex2D.width, tex2D.height), new Vector2(0.5f, 0.5f));
                spriteCache.Add(tex2D.name, sprite);
            }
        }
    }

    void LoadAllPrefab(ResourcesSystemSetting settings)
    {
        foreach (var prefab in Resources.LoadAll<GameObject>(settings.prefabBasePath))
        {
            if (!prefabCache.ContainsKey(prefab.name))
            {
                prefabCache.Add(prefab.name, prefab);
            }
        }
    }

    public AudioClip GetAudioClip(string name)
    {
        if (audioCache.TryGetValue(name, out var clip))
        {
            return clip;
        }
        Debug.LogWarning($"AudioClip with name {name} not found in cache.");
        return null;
    }

    public bool TryGetAudioClip(string name, out AudioClip clip)
    {
        return audioCache.TryGetValue(name, out clip);
    }

    public Sprite GetSprite(string name)
    {
        if (spriteCache.TryGetValue(name, out var sprite))
        {
            return sprite;
        }
        Debug.LogWarning($"Sprite with name {name} not found in cache.");
        return null;
    }

    public bool TryGetSprite(string name, out Sprite sprite)
    {
        return spriteCache.TryGetValue(name, out sprite);
    }

    public GameObject GetPrefab(string name)
    {
        if (prefabCache.TryGetValue(name, out var prefab))
        {
            return prefab;
        }
        Debug.LogWarning($"Prefab with name {name} not found in cache.");
        return null;
    }

    public bool TryGetPrefab(string name, out GameObject prefab)
    {
        return prefabCache.TryGetValue(name, out prefab);
    }

    public bool TryGetResource<T>(string name, out T resource) where T : Object
    {
        resource = Resources.Load<T>(name);
        return resource != null;
    }
}