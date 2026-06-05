using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "TankHeroArrival", menuName = "Abilities/TankHeroArrival")]
public class TankHeroArrival : CharacterAbility
{
    [SerializeField] string animStateName;

    public override IEnumerator Activate()
    {
        var cc = Caster as Hero;

        Vector3 arrivalAvaliablePoint = PP.InGameSys.CenterAnchor.position;
        cc.SuperJumpTo(arrivalAvaliablePoint);
        yield return new WaitUntil(() => cc.IsGrounded.Value);

        var dustVFX = PP.VFXSys.SpawnVFX("DustVFX", cc.transform);
        dustVFX.transform.localPosition = new Vector3(0f, 0f, -3f);

        yield return new WaitForSeconds(0.2f);

        var tauntVFX = PP.VFXSys.SpawnVFX("TauntVFX", cc.transform);
        tauntVFX.transform.position = cc.EffectAnchorTop.position + new Vector3(0f, 0f, -3f);

        cc.AnimationEventReciever.OnEventTriggered += HandleEvent;

        cc.StateMachine.ChangeState<HeroAbilityState>();

        cc.Animator.Play(animStateName);

        yield return Helper.WaitUntilAnimationFinished(cc.Animator, animStateName);

        cc.StateMachine.ChangeState<HeroIdleState>();

        cc.AnimationEventReciever.OnEventTriggered -= HandleEvent;
    }
}