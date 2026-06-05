using System;
using System.Collections;
using UnityEngine;

public class HeroIdleState : State
{
    static readonly int IdleAnimHash = Animator.StringToHash("Idle");

    Hero hero;

    float previousHealth;

    public HeroIdleState(Hero hero)
    {
        this.hero = hero;
    }

    public override void Enter()
    {
        hero.Animator.Play(IdleAnimHash);
        previousHealth = hero.Health.Value;
    }

    public override void Execute()
    {
        if (hero.Health.Value < previousHealth)
        {
            stateMachine.ChangeState<HeroHitState>();
        }

        previousHealth = hero.Health.Value;
    }
}

public class HeroHitState : State
{
    static readonly int HitAnimHash = Animator.StringToHash("Hit");

    Hero hero;

    float previousHealth;

    public HeroHitState(Hero hero)
    {
        this.hero = hero;
    }

    public override void Enter()
    {
        previousHealth = hero.Health.Value;
        hero.Animator.Play(HitAnimHash);
    }

    public override void Execute()
    {
        if (hero.Health.Value < previousHealth)
        {
            // NOTE: 또 맞았으면 맞는 애니메이션을 다시 재생
            hero.Animator.Play(HitAnimHash, 0, 0f);
            previousHealth = hero.Health.Value;
            return;
        }

        if (hero.Animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
        {
            stateMachine.ChangeState<HeroIdleState>();
        }
    }
}

public class HeroRunState : State
{
    static readonly int MoveAnimHash = Animator.StringToHash("Run");

    Hero hero;
    Type nextState;

    Vector3 targetPosition;

    public HeroRunState(Hero hero)
    {
        this.hero = hero;
    }

    public void SetNextState(Type nextState)
    {
        this.nextState = nextState;
    }

    public void SetTarget(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }

    public override void Enter()
    {
        hero.IsRunning.Value = true;
        hero.Animator.Play(MoveAnimHash);
    }

    public override void Execute()
    {
        if (HandleMove())
        {
            HandleFacing();
        }
        else
        {
            stateMachine.ChangeState(nextState);
        }
    }

    bool HandleMove()
    {
        Vector3 dir = targetPosition - hero.transform.position;

        float sqrDist = Vector3.SqrMagnitude(dir);

        if (Helper.ElapsedEqual(sqrDist, 0f))
        {
            return false;
        }

        dir.Normalize();

        hero.transform.position += dir * hero.MoveSpeed.Value * Time.deltaTime;

        return true;
    }

    void HandleFacing()
    {
        bool isRight = true;
        if (targetPosition.x > hero.transform.position.x)
        {
            isRight = true;
        }
        else if (targetPosition.x < hero.transform.position.x)
        {
            isRight = false;
        }
        else
        {
            return;
        }

        hero.SetFacing(isRight);
    }

    public override void Exit()
    {
        hero.IsRunning.Value = false;
    }
}

public class HeroJumpState : State
{
    static readonly int JumpAnimHash = Animator.StringToHash("Jump");

    Hero hero;

    Vector3 targetPosition;

    public HeroJumpState(Hero hero)
    {
        this.hero = hero;
    }

    public void SetTarget(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }

    public override void Enter()
    {
        hero.Look(targetPosition);

        hero.IsGrounded.Value = false;
        hero.StartCoroutine(ExecuteCo());
    }

    IEnumerator ExecuteCo()
    {
        hero.Animator.Play(JumpAnimHash);

        yield return new WaitForSeconds(0.2f);

        Vector3 startPoint = hero.Position;
        Vector3 endPoint = targetPosition;
        Vector3 pivotPoint = Vector3.Lerp(startPoint, endPoint, 0.5f) + Vector3.up * 2.0f;

        float jumpDuration = 0.4f;
        float time = 0f;

        while (time < jumpDuration)
        {
            float t = time / jumpDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            Vector3 m1 = Vector3.Lerp(startPoint, pivotPoint, smoothT);
            Vector3 m2 = Vector3.Lerp(pivotPoint, endPoint, smoothT);
            hero.Position = Vector3.Lerp(m1, m2, smoothT);

            time += Time.deltaTime;
            yield return null;
        }

        hero.Position = endPoint;

        yield return Helper.WaitUntilAnimationFinished(hero.Animator, JumpAnimHash);

        stateMachine.ChangeState<HeroIdleState>();
    }

    public override void Exit()
    {
        hero.IsGrounded.Value = true;
    }
}

public class HeroSuperJumpState : State
{
    static readonly int JumpAnimHash = Animator.StringToHash("Jump");

    Hero hero;
    Vector3 targetPosition;

    public HeroSuperJumpState(Hero hero)
    {
        this.hero = hero;
    }

    public void SetTarget(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }

    public override void Enter()
    {
        hero.IsGrounded.Value = false;
        hero.StartCoroutine(ExecuteCo());
    }

    private IEnumerator ExecuteCo()
    {
        hero.Animator.Play(JumpAnimHash);

        yield return new WaitForSeconds(0.2f);

        float maxHeight = hero.Position.y + 25f;
        float jumpSpeed = 68f;
        while (hero.Position.y < maxHeight)
        {
            hero.Position += Vector3.up * jumpSpeed * Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        hero.Position = new Vector3(targetPosition.x, maxHeight, targetPosition.z);

        float fallSpeed = 0f;
        float gravity = 200f;

        while (hero.Position.y > targetPosition.y)
        {
            fallSpeed += gravity * Time.deltaTime;
            hero.Position += Vector3.down * fallSpeed * Time.deltaTime;
            yield return null;
        }

        hero.Position = targetPosition;
        
        yield return Helper.WaitUntilAnimationFinished(hero.Animator, JumpAnimHash);

        stateMachine.ChangeState<HeroIdleState>();
    }

    public override void Exit()
    {
        hero.IsGrounded.Value = true;
    }
}

public class HeroStunState : State
{
    static readonly int StunAnimHash = Animator.StringToHash("Stun");

    Hero hero;

    public HeroStunState(Hero hero)
    {
        this.hero = hero;
    }

    public override void Enter()
    {
        hero.Animator.Play(StunAnimHash);
    }
}

public class HeroLoseState : State
{
    static readonly int LoseAnimHash = Animator.StringToHash("Lose");

    Hero hero;

    public HeroLoseState(Hero hero)
    {
        this.hero = hero;
    }

    public override void Enter()
    {
        hero.Animator.Play(LoseAnimHash);
    }
}

public class HeroAbilityState : State
{
    // TODO: Nothing to do for now
}