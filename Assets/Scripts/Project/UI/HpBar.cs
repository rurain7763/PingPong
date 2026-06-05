using UnityEngine;

public class HpBar : MonoBehaviour
{
    [SerializeField, Reference("BuffListDisplayer")] private BuffListDisplayer buffListDisplayer;
    [SerializeField, Reference("FillArea")] private RectTransform fillAreaTransform;
    [SerializeField, Reference("FillArea/HpFill")] private RectTransform hpFillTransform;
    [SerializeField, Reference("FillArea/BarrierFill")] private RectTransform barrierFillTransform;

    private float maxHp;
    private float hp;
    private float barrier;

    Camera uiCamera;
    Transform anchor;

    void Update()
    {
        if (uiCamera == null || anchor == null)
        {
            return;
        }

        var rectTransform = transform as RectTransform;
        rectTransform.anchoredPosition = Helper.GetLocalPoint(uiCamera, rectTransform, anchor.position);
    }

    public void SetBuffSystem(BuffSystem buffSystem)
    {
        buffListDisplayer.SetBuffSystem(buffSystem);
    }

    public void SetHp(float hp, float maxHp)
    {
        this.maxHp = maxHp;
        this.hp = hp;
        UpdateFillImages();
    }

    public void SetBarrier(float barrier)
    {
        this.barrier = barrier;
        UpdateFillImages();
    }

    private void UpdateFillImages()
    {
        float fillAreaWidth = fillAreaTransform.rect.width;

        float total = hp + barrier;
        float totalRatio = total / maxHp;

        if (totalRatio > 1.0)
        {
            float hpRatio = hp / total;
            float barrierRatio = barrier / total;

            hpFillTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillAreaWidth * hpRatio);
            barrierFillTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillAreaWidth * barrierRatio);
        }
        else
        {
            float hpRatio = hp / maxHp;
            float barrierRatio = barrier / maxHp;

            hpFillTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillAreaWidth * hpRatio);
            barrierFillTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillAreaWidth * barrierRatio);
        }
    }

    public void SetAnchor(Camera uiCamera, Transform anchor)
    {
        this.uiCamera = uiCamera;
        this.anchor = anchor;
    }

    [ContextMenu("Test Update Fill Images")]
    private void TestUpdateFillImages()
    {
        float randomMaxHp = Random.Range(50f, 200f);
        float randomHp = Random.Range(0f, randomMaxHp);
        float randomBarrier = Random.Range(0f, randomMaxHp - randomHp);

        SetHp(randomHp, randomMaxHp);
        SetBarrier(randomBarrier);
    }
}
