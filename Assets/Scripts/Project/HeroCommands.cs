using System.Collections;
using UnityEngine;

public class HeroActivateAbilityCommand : Command
{
    override public bool IsExcuted => isExcuted;

    override public bool IsCompleted => isCompleted;

    Hero hero;
    int abilityIndex;
    Character target;

    Vector3 originalPosition;

    bool isExcuted = false;
    bool isCompleted = false;

    public HeroActivateAbilityCommand(Hero hero, int abilityIndex, Character target)
    {
        this.hero = hero;
        this.abilityIndex = abilityIndex;
        this.target = target;
        originalPosition = hero.transform.position;
    }

    override public void Execute()
    {
        isExcuted = true;
        isCompleted = false;
        hero.StartCoroutine(ExcuteCo());
    }

    IEnumerator ExcuteCo()
    {
        Logger.Info("HeroActivateAbilityCommand: Executing ability " + abilityIndex + " on target " + target.name);

        bool completed = false;
        hero.ActivateAbility(abilityIndex, target, () => completed = true);

        yield return new WaitUntil(() => completed);

        Logger.Info("HeroActivateAbilityCommand: Ability execution completed");

        if (!hero.IsNearly(originalPosition))
        {
            Logger.Info("HeroActivateAbilityCommand: Returning to original position");

            hero.JumpTo(originalPosition);

            yield return new WaitUntil(() => hero.IsGrounded.Value);

            hero.Look(target.transform.position);

            Logger.Info("HeroActivateAbilityCommand: Returned to original position");
        }

        isCompleted = true;
    }

    override public void Undo()
    {
        // TODO: Implement undo logic if applicable
    }
}