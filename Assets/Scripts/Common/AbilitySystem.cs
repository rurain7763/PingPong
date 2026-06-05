using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class AbilityEffect
{
    protected Ability ability;

    virtual public void Init(Ability ability)
    {
        this.ability = ability;
    }

    abstract public void OnCast();
    abstract public void OnHit(MonoBehaviour target);
}

public abstract class AbilityTargetStrategy
{
    protected Ability ability;

    virtual public bool CanHaveMultipleTargets => false;

    virtual public void Init(Ability ability)
    {
        this.ability = ability;
    }

    abstract public bool CanBeTarget(MonoBehaviour target);
    abstract public List<MonoBehaviour> GetTargets();
    abstract public List<MonoBehaviour> GetTargetCandidates();
}

public abstract class Ability : ScriptableObject
{
    [SerializeField] private float maxCooldown;
    [SerializeReference, SubclassSelector] private AbilityEffect[] effects = Array.Empty<AbilityEffect>();
    [SerializeReference, SubclassSelector] private AbilityTargetStrategy targetStrategy;
    
    public int AbilityIndex { get; set; } = -1;

    public IReadOnlyList<AbilityEffect> Effects => effects;
    public AbilityTargetStrategy TargetStrategy => targetStrategy;

    public float Cooldown
    {
        get => cooldown;
        set
        {
            if (cooldown != value)
            {
                cooldown = Mathf.Clamp(value, 0, maxCooldown);
                OnCooldownChanged?.Invoke();
            }
        }
    }

    public float MaxCooldown
    {
        get => maxCooldown;
        set
        {
            if (maxCooldown != value)
            {
                maxCooldown = Mathf.Max(0, value);
                Cooldown = Math.Min(Cooldown, maxCooldown);
                OnCooldownChanged?.Invoke();
            }
        }
    }

    public MonoBehaviour Caster { get; set; }
    public MonoBehaviour CasterTarget { get; set; }

    private float cooldown = 0f;

    public event Action OnCooldownChanged;

    virtual public void Init()
    {
        for (int i = 0; i < effects.Length; i++)
        {
            effects[i].Init(this);
        }

        targetStrategy.Init(this);
    }

    virtual public bool CanActivate()
    {
        return !IsOnCooldown();
    }

    abstract public IEnumerator Activate();

    public bool IsOnCooldown()
    {
        return Cooldown > 0f;
    }

    public bool HasCooldown()
    {
        return MaxCooldown > 0f;
    }
}

public class AbilitySystem : MonoBehaviour
{
    [SerializeField] private List<Ability> abilities = new();

    public IReadOnlyList<Ability> Abilities => abilityInstances;
    public int AbilityCount => abilityInstances.Count;

    public event Action<Ability> OnAbilityActivate;

    List<Ability> abilityInstances = new();

    public void Init(MonoBehaviour owner)
    {
        abilityInstances = new List<Ability>(abilities.Count);
        for (int i = 0; i < abilities.Count; i++)
        {
            var ability = abilities[i];

            var instance = Instantiate(ability);
            instance.AbilityIndex = i;
            instance.Caster = owner;
            instance.Init();

            abilityInstances.Add(instance);
        }
    }

    private bool CheckValidIndex(int index)
    {
        if (index < 0 || index >= abilities.Count)
        {
            Logger.Error($"Ability index {index} is out of range.");
            return false;
        }

        return true;
    }

    public Ability GetAbility(int index)
    {
        if (!CheckValidIndex(index))
        {
            return null;
        }

        return abilityInstances[index];
    }

    public void Tick(float delta)
    {
        for (int i = 0; i < abilityInstances.Count; i++)
        {
            var ability = abilityInstances[i];
            if (!ability.IsOnCooldown())
            {
                continue;
            }

            ability.Cooldown -= delta;
        }
    }

    public Ability Activate(int index, MonoBehaviour casterTarget, Action onComplete = null)
    {
        if (!CheckValidIndex(index))
        {
            Logger.Warn($"Cannot activate ability at invalid index {index}.");
            return null;
        }

        var ability = abilityInstances[index];
        ability.CasterTarget = casterTarget;

        if (!ability.CanActivate())
        {
            Logger.Warn($"Ability {ability.name} cannot be activated.");
            return null;
        }

        ability.Cooldown = ability.MaxCooldown;
        StartCoroutine(ActivateCo(ability, onComplete));

        return ability;
    }

    private IEnumerator ActivateCo(Ability ability, Action onComplete)
    {
        OnAbilityActivate?.Invoke(ability);

        yield return ability.Activate();

        onComplete?.Invoke();
    }
}