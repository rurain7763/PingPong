using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BuffListDisplayer : MonoBehaviour
{
    [SerializeField] private BuffSlotPool buffSlotPool;
    [SerializeField] private RectTransform buffSlotContainer;

    BuffSystem buffSystem;

    private void Awake()
    {
        buffSlotPool.Initialize();
    }

    private void Update()
    {
        if (buffSystem == null)
        {
            return;
        }

        SetBuffListFromBuffSystem();
    }

    private void SetBuffListFromBuffSystem()
    {
        List<Buff> sortedBuffs = new();
        buffSystem.EachBuffs(buff =>
        {
            sortedBuffs.Add(buff);

            Helper.SortAtLast(sortedBuffs, (a, b) =>
            {
                int buffTypeA = (int)a.Category;
                int buffTypeB = (int)b.Category;

                if (buffTypeA != buffTypeB)
                {
                    return buffTypeA < buffTypeB ? 1 : -1;
                }

                return 0;
            });
        });

        buffSlotPool.ReleaseAllObjects();
        for (int i = 0; i < sortedBuffs.Count; i++)
        {
            PingPongBuff buff = sortedBuffs[i] as PingPongBuff;

            BuffSlot slot = buffSlotPool.GetObject();
            slot.SetBuff(buff);

            slot.transform.SetParent(buffSlotContainer, false);
            slot.transform.SetAsLastSibling();
        }
    }

    public void SetBuffSystem(BuffSystem buffSystem)
    {
        this.buffSystem = buffSystem;
    }
}
