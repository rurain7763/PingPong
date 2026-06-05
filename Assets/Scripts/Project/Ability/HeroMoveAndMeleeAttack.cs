using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "HeroMeleeAttack", menuName = "Abilities/HeroMeleeAttack")]
public class HeroMoveAndMeleeAttack : CharacterAbility
{
    [SerializeField] string animationStateName;

    public override IEnumerator Activate()
    {
        var cc = Caster as Hero;
        var tc = CasterTarget as Character;

        currentDamageIndex = 0;

        if (cc != tc)
        {
            while (true)
            {
                Vector3 attackAvaliablePoint = tc.GetNearestPoint(cc);
                if (cc.IsNearly(attackAvaliablePoint))
                {
                    break;
                }

                cc.MoveTo(attackAvaliablePoint);

                yield return null;
            }
        }

        cc.AnimationEventReciever.OnEventTriggered += HandleEvent;

        cc.StateMachine.ChangeState<HeroAbilityState>();

        cc.Animator.Play(animationStateName);

        yield return Helper.WaitUntilAnimationFinished(cc.Animator, animationStateName);

        cc.StateMachine.ChangeState<HeroIdleState>();

        cc.AnimationEventReciever.OnEventTriggered -= HandleEvent;
    }
}