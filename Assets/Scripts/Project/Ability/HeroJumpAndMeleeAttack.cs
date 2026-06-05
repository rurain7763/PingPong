using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "HeroJumpAndMeleeAttack", menuName = "Abilities/HeroJumpAndMeleeAttack")]
public class HeroJumpAndMeleeAttack : CharacterAbility
{
    [SerializeField] string attackAnimationStateName;
    [SerializeField] string hitVFXName;

    public override IEnumerator Activate()
    {
        var cc = Caster as Hero;
        var tc = CasterTarget as Character;

        currentDamageIndex = 0;

        if (cc != tc)
        {
            Vector3 attackAvaliablePoint = tc.GetNearestPoint(cc);
            cc.JumpTo(attackAvaliablePoint);
            yield return new WaitUntil(() => cc.IsGrounded.Value);
        }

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