using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffSlot : MonoBehaviour
{
    [SerializeField, Reference()] private Image backgroundImage;
    [SerializeField, Reference("Image_Icon")] private Image iconImage;
    [SerializeField, Reference("Text_Turn")] private TMP_Text remainTurnText;
    [SerializeField, Reference("Text_Stack")] private TMP_Text stackText;

    Buff buff;

    private void OnDestroy()
    {
        if (buff != null)
        {
            buff.OnDurationChanged -= SetDurationText;
            buff.OnStackCountChanged -= SetStackText;
        }
    }

    public void SetBuff(PingPongBuff buff)
    {
        if (this.buff != null)
        {
            this.buff.OnDurationChanged -= SetDurationText;
            this.buff.OnStackCountChanged -= SetStackText;
        }

        this.buff = buff;

        if (PP.ResourcesSys.TryGetSprite(Local.GetBuffIconPath(buff.BuffType), out var iconSprite))
        {
            iconImage.sprite = iconSprite;

            switch (buff.Category)
            {
                case BuffCategory.Neutral:
                    iconImage.color = Color.gray;
                    break;
                case BuffCategory.Positive:
                    iconImage.color = Color.blue;
                    break;
                case BuffCategory.Negative:
                    iconImage.color = Color.red;
                    break;
            }
        }
        else
        {
            Debug.LogError($"Failed to load buff icon for Buff ID: {buff.ID}");
        }

        SetBackground();
        SetDurationText();
        SetStackText();

        buff.OnDurationChanged += SetDurationText;
        buff.OnStackCountChanged += SetStackText;
    }

    private void SetBackground()
    {
        if (buff.IsInfinite())
        {
            backgroundImage.color = Color.yellow;
        }
        else
        {
            backgroundImage.color = Color.black;
        }
    }

    private void SetDurationText()
    {
        if (buff.IsInfinite() || buff.Duration <= 1.0)
        {
            remainTurnText.gameObject.SetActive(false);
        }
        else
        {
            remainTurnText.gameObject.SetActive(true);
            remainTurnText.text = buff.Duration.ToString("F0");
        }
    }

    private void SetStackText()
    {
        if (buff.StackCount > 1)
        {
            stackText.gameObject.SetActive(true);
            stackText.text = buff.StackCount.ToString();
        }
        else
        {
            stackText.gameObject.SetActive(false);
        }
    }
}
