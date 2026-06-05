using Gpm.Ui;
using TMPro;
using UnityEngine;

public class InboxScrollItemSlotData : InfiniteScrollData
{
    public string Title;
    public string Content;
}

public class InboxScrollItemSlot : InfiniteScrollItem
{
    [SerializeField, Reference("Text_Message1")] private TMP_Text titleText;
    [SerializeField, Reference("Text_Message2")] private TMP_Text contentText;

    public override void UpdateData(InfiniteScrollData scrollData)
    {
        var data = scrollData as InboxScrollItemSlotData;

        titleText.text = data.Title;
        contentText.text = data.Content;
    }
}