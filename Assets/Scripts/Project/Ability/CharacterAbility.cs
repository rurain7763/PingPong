using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterAbility : Ability
{
    [SerializeField] uint abilityID;
    [SerializeField] bool playCutscene;

    protected int currentDamageIndex;

    public Dictionary<Character, List<NetDamage>> Damages { get; set; } = new();
    public Dictionary<Character, List<NetBuff>> AppliedBuffs { get; set; } = new();

    public uint AbilityID => abilityID;
    public bool PlayCutscene => playCutscene;

    public void ClearNetDatas()
    {
        Damages.Clear();
        AppliedBuffs.Clear();
    }

    public void SetNetDamages(Character target, List<NetDamage> netDamages)
    {
        Damages[target] = netDamages;
    }

    public void AddAppliedNetBuff(Character target, NetBuff buff)
    {
        if (!AppliedBuffs.ContainsKey(target))
        {
            AppliedBuffs[target] = new List<NetBuff>();
        }

        AppliedBuffs[target].Add(buff);
    }

    abstract override public IEnumerator Activate();

    protected void HandleEvent(string eventName)
    {
        switch (eventName)
        {
            case "attack": HandleAttackEvent(eventName); break;
            case "apply_buff": HandleApplyBuffEvent(eventName); break;
        }
    }

    virtual protected void HandleAttackEvent(string eventName)
    {
        var cc = Caster as Hero;

        foreach (var (tc, netDamages) in Damages)
        {
            if (currentDamageIndex >= netDamages.Count)
            {
                continue;
            }

            Damage damage = new Damage
            {
                Source = cc,
                Target = tc,
                Amount = netDamages[currentDamageIndex].amount,
                IsCritical = netDamages[currentDamageIndex].is_critical
            };

            tc.TakeDamage(damage);
        }

        ++currentDamageIndex;
    }

    virtual protected void HandleApplyBuffEvent(string eventName)
    {
        var cc = Caster as Hero;
        foreach (var (tc, netBuffs) in AppliedBuffs)
        {
            foreach (var netBuff in netBuffs)
            {
                var buff = Local.GenerateBuffFromNetFormat(netBuff);
                tc.BuffSystem.AddBuff(buff);
            }
        }
    }
}

[Serializable]
public class TargetSelf : AbilityTargetStrategy
{
    public override bool CanBeTarget(MonoBehaviour target)
    {
        return target == ability.Caster;
    }

    public override List<MonoBehaviour> GetTargetCandidates()
    {
        return new List<MonoBehaviour>() { ability.Caster };
    }

    public override List<MonoBehaviour> GetTargets()
    {
        return GetTargetCandidates();
    }
}

[Serializable]
public class SelectedEnemy : AbilityTargetStrategy
{
    [SerializeField] bool includeDead = false;

    public override bool CanBeTarget(MonoBehaviour target)
    {
        var cc = ability.Caster as Character;
        var tc = target as Character;

        if (tc == null)
        {
            return false;
        }

        if (PP.InGameSys.IsAlly(cc, tc))
        {
            return false;
        }

        if (!includeDead && !tc.IsAlive.Value)
        {
            return false;
        }

        return true;
    }

    public override List<MonoBehaviour> GetTargets()
    {
        if (ability.CasterTarget == null)
        {
            return new List<MonoBehaviour>();
        }

        return new List<MonoBehaviour>() { ability.CasterTarget };
    }

    public override List<MonoBehaviour> GetTargetCandidates()
    {
        var cc = ability.Caster as Character;

        List<MonoBehaviour> result = new List<MonoBehaviour>();
        PP.InGameSys.EachOpponents(cc, (opponent) =>
        {
            if (CanBeTarget(opponent))
            {
                result.Add(opponent);
            }
        });

        return result;
    }
}

[Serializable]
public class SelectedAlly : AbilityTargetStrategy
{
    [SerializeField] bool includeDead = false;
    [SerializeField] bool includeSelf = true;

    public override bool CanBeTarget(MonoBehaviour target)
    {
        var cc = ability.Caster as Character;
        var tc = target as Character;

        if (tc == null)
        {
            return false;
        }

        if (!PP.InGameSys.IsAlly(cc, tc))
        {
            return false;
        }

        if (!includeSelf && tc == cc)
        {
            return false;
        }

        if (!includeDead && !tc.IsAlive.Value)
        {
            return false;
        }

        return true;
    }

    public override List<MonoBehaviour> GetTargets()
    {
        if (ability.CasterTarget == null)
        {
            return new List<MonoBehaviour>();
        }

        return new List<MonoBehaviour>() { ability.CasterTarget };
    }

    public override List<MonoBehaviour> GetTargetCandidates()
    {
        var cc = ability.Caster as Character;

        List<MonoBehaviour> result = new List<MonoBehaviour>();
        PP.InGameSys.EachAllies(cc, (ally) =>
        {
            if (CanBeTarget(ally))
            {
                result.Add(ally);
            }
        });

        return result;
    }
}

[Serializable]
public class AllEnemies : AbilityTargetStrategy
{
    [SerializeField] bool includeDead = false;

    override public bool CanHaveMultipleTargets => true;

    public override bool CanBeTarget(MonoBehaviour target)
    {
        var cc = ability.Caster as Character;
        var tc = target as Character;

        if (tc == null)
        {
            return false;
        }

        if (PP.InGameSys.IsAlly(cc, tc))
        {
            return false;
        }

        if (!includeDead && !tc.IsAlive.Value)
        {
            return false;
        }

        return true;
    }

    public override List<MonoBehaviour> GetTargetCandidates()
    {
        var cc = ability.Caster as Character;

        List<MonoBehaviour> result = new List<MonoBehaviour>();
        PP.InGameSys.EachOpponents(cc, (opponent) =>
        {
            if (CanBeTarget(opponent))
            {
                result.Add(opponent);
            }
        });

        return result;
    }

    public override List<MonoBehaviour> GetTargets()
    {
        return GetTargetCandidates();
    }
}

[Serializable]
public class AllAllies : AbilityTargetStrategy
{
    [SerializeField] bool includeDead = false;
    [SerializeField] bool includeSelf = true;

    override public bool CanHaveMultipleTargets => true;

    public override bool CanBeTarget(MonoBehaviour target)
    {
        var cc = ability.Caster as Character;

        var tc = target as Character;
        if (tc == null)
        {
            return false;
        }

        if (!PP.InGameSys.IsAlly(cc, tc))
        {
            return false;
        }

        if (!includeSelf && tc == cc)
        {
            return false;
        }

        if (!includeDead && !tc.IsAlive.Value)
        {
            return false;
        }

        return true;
    }

    public override List<MonoBehaviour> GetTargetCandidates()
    {
        var cc = ability.Caster as Character;
        List<MonoBehaviour> result = new List<MonoBehaviour>();
        PP.InGameSys.EachAllies(cc, (ally) =>
        {
            if (CanBeTarget(ally))
            {
                result.Add(ally);
            }
        });
        return result;
    }

    public override List<MonoBehaviour> GetTargets()
    {
        return GetTargetCandidates();
    }
}