using UnityEngine;
using Gpm.Ui;
using TMPro;
using System;
using System.Collections.Generic;

public enum ChatScrollItemSlotType
{
    CurrentUser,
    OtherUser
}

public class ChatScrollItemSlotData : InfiniteScrollData
{
    public ChatScrollItemSlotType Type;
    public string Nickname;
    public string Message;
}

public class ChatScrollItemSlot : InfiniteScrollItem
{
    [Serializable]
    class SlotEntry
    {
        public GameObject RootObject;
        public TMP_Text Nicknametext;
        public TMP_Text MessageText;
    }

    [SerializeField] private SlotEntry currentUserEntry;
    [SerializeField] private SlotEntry otherUserEntry;

    public override void UpdateData(InfiniteScrollData scrollData)
    {
        base.UpdateData(scrollData);

        var data = scrollData as ChatScrollItemSlotData;

        SlotEntry entryToUpdate = null;
        List<SlotEntry> entryToDisable = new();

        switch (data.Type)
        {
            case ChatScrollItemSlotType.CurrentUser:
                entryToUpdate = currentUserEntry;
                entryToDisable.Add(otherUserEntry);
                break;
            case ChatScrollItemSlotType.OtherUser:
                entryToUpdate = otherUserEntry;
                entryToDisable.Add(currentUserEntry);
                break;
        }

        entryToUpdate.RootObject.SetActive(true);
        entryToUpdate.Nicknametext.text = data.Nickname;
        entryToUpdate.MessageText.text = data.Message;

        foreach (var entry in entryToDisable)
        {
            entry.RootObject.SetActive(false);
        }
    }
}