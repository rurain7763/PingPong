using Gpm.Ui;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatUI : PopupUI
{
    [Reference("Popup/Root_Loading")] public GameObject loadingRoot;
    [Reference("Popup/Root_Chat")] public GameObject chatRoot;
    [Reference("Popup/Root_Chat/InputField_Chat")] public TMP_InputField messageInputField;
    [Reference("Popup/Root_Chat/Button_Send")] public Button sendButton;
    [Reference("Popup/Root_Chat/ScrollRect")] public InfiniteScroll chatScroll;
    [Reference("Popup/Top/Button_Close")] public Button closeButton;

    UserInfoDataTable currentUserInfoDataTable;

    private void Start()
    {
        currentUserInfoDataTable = PP.UserDataSys.GetTable<UserInfoDataTable>();
    }

    private void Update()
    {
        if (messageInputField.isFocused && Input.GetKeyDown(KeyCode.Return))
        {
            sendButton.onClick.Invoke();
        }
    }

    public void SetAsLodingMode()
    {
        loadingRoot.SetActive(true);
        chatRoot.SetActive(false);
    }

    public void SetAsChatMode()
    {
        loadingRoot.SetActive(false);
        chatRoot.SetActive(true);
    }

    public void SetOnClickSend(Action<string> onClick)
    {
        sendButton.onClick.RemoveAllListeners();
        sendButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            string message = messageInputField.text;
            onClick?.Invoke(message);
            messageInputField.text = string.Empty;
        });
    }

    public void SetOnClickClose(Action onClick)
    {
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
            CloseThis();
        });
    }

    public void AddCurrentUserChatSlot(string message)
    {
        var data = new ChatScrollItemSlotData
        {
            Type = ChatScrollItemSlotType.CurrentUser,
            Nickname = currentUserInfoDataTable.NickName,
            Message = message
        };

        chatScroll.InsertData(data, true);
        chatScroll.MoveToLastData();
    }

    public void AddOtherUserChatSlot(string fullMessage)
    {
        Local.ParseChatMessage(fullMessage, out ulong uuid, out string nickName, out string message);

        var data = new ChatScrollItemSlotData
        {
            Type = ChatScrollItemSlotType.OtherUser,
            Nickname = nickName,
            Message = message
        };

        chatScroll.InsertData(data, true);
        chatScroll.MoveToLastData();
    }

    public void AddUserChatSlots(ReadOnlySpan<string> chatFullMessages)
    {
        ChatScrollItemSlotData[] datas = new ChatScrollItemSlotData[chatFullMessages.Length];
        for (int i = 0; i < chatFullMessages.Length; i++)
        {
            Local.ParseChatMessage(chatFullMessages[i], out ulong uuid, out string nickName, out string message);

            var data = new ChatScrollItemSlotData
            {
                Nickname = nickName,
                Message = message
            };

            if (uuid == currentUserInfoDataTable.UUID)
            {
                data.Type = ChatScrollItemSlotType.CurrentUser;
            }
            else
            {
                data.Type = ChatScrollItemSlotType.OtherUser;
            }

            datas[i] = data;
        }

        chatScroll.InsertData(datas, true);
        chatScroll.MoveToLastData();
    }
}