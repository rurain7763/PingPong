using UnityEngine;

public class FloatingTextPool : ObjectPool<FloatingText>
{
    override protected void OnGetObject(FloatingText obj)
    {
        obj.SetText("");
        obj.SetTextColor(Color.white);
    }

    public FloatingText GetObjectAtWorldPosition(Camera camera, Vector3 worldPosition)
    {
        FloatingText obj = GetObject();
        
        var rectTransform = obj.transform as RectTransform;
        rectTransform.anchoredPosition = Helper.GetLocalPoint(camera, rectTransform, worldPosition);

        return obj;
    }
}