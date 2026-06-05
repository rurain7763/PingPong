using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "HeroRangedAttack", menuName = "Abilities/HeroRangedAttack")]
public class HeroRangedAttack : CharacterAbility
{
    [SerializeField] string attackAnimationStateName;
    [SerializeField] string hitVFXName;

    public override IEnumerator Activate()
    {
        var cc = Caster as Hero;

        currentDamageIndex = 0;

        cc.AnimationEventReciever.OnEventTriggered += HandleEvent;

        cc.StateMachine.ChangeState<HeroAbilityState>();

        cc.Animator.Play(attackAnimationStateName);

        yield return Helper.WaitUntilAnimationFinished(cc.Animator, attackAnimationStateName);

        cc.StateMachine.ChangeState<HeroIdleState>();

        cc.AnimationEventReciever.OnEventTriggered -= HandleEvent;
    }

    protected override void HandleAttackEvent(string eventName)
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

            if (!string.IsNullOrEmpty(hitVFXName))
            {
                var vfx = PP.VFXSys.SpawnVFX(hitVFXName);
                vfx.transform.position = tc.EffectAnchorCenter.position + new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f), -0.5f);
            }

            tc.TakeDamage(damage);
        }

        ++currentDamageIndex;
    }
}