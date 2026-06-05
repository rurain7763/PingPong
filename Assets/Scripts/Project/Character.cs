using System;
using UnityEngine;

public class Character : MonoBehaviour
{
    public uint ID;

    [Reference("Mesh")] public Animator Animator;
    [Reference("Mesh")] public AnimationEventReciever AnimationEventReciever;

    [Reference("Extent")] public Collider2D BoundsCollider;

    [Reference("HpBar_Anchor")] public Transform HpBarAnchor;
    [Reference("Effect_Anchor_Top")] public Transform EffectAnchorTop;
    [Reference("Effect_Anchor_Center")] public Transform EffectAnchorCenter;
    [Reference("FloatingText_Anchor")] public Transform FloatingTextAnchor;

    public ulong UUID { get; set; }

    public StatSystem StatSystem = new();
    public BuffSystem BuffSystem = new();

    public float HalfWidth
    {
        get
        {
            return BoundsCollider.bounds.extents.x;
        }
    }

    public Vector3 Position
    {
        get
        {
            return transform.position;
        }
        set
        {
            transform.position = value;
        }
    }

    public Vector3 HpBarPos
    {
        get
        {
            return HpBarAnchor.position;
        }
    }

    public Vector3 FloatingTextPos
    {
        get
        {
            return FloatingTextAnchor.position;
        }
    }

    public ObservableValue<bool> IsAlive = new(true);
    public ObservableValue<bool> IsGrounded = new(true);
    public ObservableValue<bool> IsStunned = new(false);
    public ObservableValue<bool> IsRunning = new(false);
    public ObservableValue<bool> FacingRight = new(true);

    public ObservableValue<float> Health = new(0);
    public ObservableValue<float> Barrier = new(0);
    public ObservableValue<float> MoveSpeed = new(0);

    public event Action<Damage> OnTakeDamage;
    public event Action<Heal> OnTakeHeal;
    public event Action<Barrier> OnTakeBarrier;

    public void SetFacing(bool isRight)
    {
#if false // Use scale to flip
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (isRight ? 1f : -1f);
        transform.localScale = scale;
#else // Use rotation to flip
        Vector3 rotation = transform.eulerAngles;
        rotation.y = isRight ? 0f : 180f;
        transform.eulerAngles = rotation;
#endif

        FacingRight.Value = isRight;
    }

    public void Look(Vector3 target)
    {
        SetFacing(target.x > transform.position.x);
    }

    public Vector3 GetNearestPoint(Character target, float padding = 0f)
    {
        Vector3 result = transform.position;

        float dist = HalfWidth + target.HalfWidth + padding;
        bool isRight = target.transform.position.x > transform.position.x;

        result.x += isRight ? dist : -dist;

        return result;
    }

    public bool IsNearly(Vector3 targetPosition)
    {
        float sqrDist = Vector3.SqrMagnitude(targetPosition - Position);
        return Helper.ElapsedEqual(sqrDist, 0f);
    }

    public void TakeDamage(Damage damage)
    {
        if (!IsAlive.Value)
        {
            return;
        }

        float finalAmount = damage.Amount;

        if (Barrier.Value > 0)
        {
            finalAmount = Math.Max(0, damage.Amount - Barrier.Value);
            Barrier.Value = Math.Max(0, Barrier.Value - damage.Amount);
        }

        Health.Value = Math.Max(0, Health.Value - finalAmount);
        if (Health.Value <= 0)
        {
            IsAlive.Value = false;
        }

        OnTakeDamage?.Invoke(damage);
    }

    public void TakeHeal(Heal heal)
    {
        if (!IsAlive.Value)
        {
            return;
        }

        Health.Value = Math.Min(Health.Value + heal.Amount, StatSystem.GetStat<HpStat>().FinalValue);
        if (Health.Value > 0)
        {
            IsAlive.Value = true;
        }

        OnTakeHeal?.Invoke(heal);
    }

    public void TakeBarrier(Barrier barrier)
    {
        if (!IsAlive.Value)
        {
            return;
        }

        Barrier.Value = Math.Max(0, Barrier.Value + barrier.Amount);
        OnTakeBarrier?.Invoke(barrier);
    }
}
