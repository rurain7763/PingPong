using System.Collections;
using UnityEngine;

// TODO: change this class name to nothing just play animation and handle events
[CreateAssetMenu(fileName = "HeroApplyBuff", menuName = "Abilities/HeroApplyBuff")]
public class HeroApplyBuff : CharacterAbility
{
    [SerializeField] string animationStateName;
    [SerializeField] string buffVFXName;

    public override IEnumerator Activate()
    {
        var cc = Caster as Hero;

        cc.AnimationEventReciever.OnEventTriggered += HandleEvent;

        cc.StateMachine.ChangeState<HeroAbilityState>();

        cc.Animator.Play(animationStateName);

        yield return Helper.WaitUntilAnimationFinished(cc.Animator, animationStateName);

        cc.StateMachine.ChangeState<HeroIdleState>();

        cc.AnimationEventReciever.OnEventTriggered -= HandleEvent;
    }

    protected override void HandleApplyBuffEvent(string eventName)
    {
        var cc = Caster as Hero;
        foreach (var (tc, netBuffs) in AppliedBuffs)
        {
            foreach (var netBuff in netBuffs)
            {
                var buff = Local.GenerateBuffFromNetFormat(netBuff);
                tc.BuffSystem.AddBuff(buff);
            }

            if (!string.IsNullOrEmpty(buffVFXName))
            {
                var vfx = PP.VFXSys.SpawnVFX(buffVFXName);
                vfx.transform.position = tc.Position + new Vector3(0f, 0f, -0.5f);
            }
        }
    }
}