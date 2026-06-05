using UnityEngine;

public class CharacterVFXSystem : MonoBehaviour
{
    [SerializeField] private string stunVFXName;
    [SerializeField] private string barrierVFXName;

    private Character character;

    private VFX stunEffect;
    private VFX barrierEffect;

    private void Awake()
    {
        character = GetComponent<Character>();
    }

    private void Update()
    {
        HandleStunVFX(character.IsAlive.Value && character.IsStunned.Value);
        HandleBarrierVFX(character.Barrier.Value > 0);
    }

    private void HandleStunVFX(bool isStunned)
    {
        if (isStunned)
        {
            if (stunEffect == null)
            {
                stunEffect = PP.VFXSys.SpawnVFX(stunVFXName, character.EffectAnchorTop);
            }
        }
        else
        {
            if (stunEffect != null)
            {
                PP.VFXSys.DestroyVFX(stunEffect);
                stunEffect = null;
            }
        }
    }

    private void HandleBarrierVFX(bool hasBarrier)
    {
        if (hasBarrier)
        {
            if (barrierEffect == null)
            {
                barrierEffect = PP.VFXSys.SpawnVFX(barrierVFXName, character.EffectAnchorCenter);
            }
        }
        else
        {
            if (barrierEffect != null)
            {
                PP.VFXSys.DestroyVFX(barrierEffect);
                barrierEffect = null;
            }
        }
    }
}