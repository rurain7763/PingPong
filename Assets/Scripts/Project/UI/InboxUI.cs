using Gpm.Ui;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InboxUI : PopupUI
{
    [SerializeField, Reference("Popup/Root_Activate")] private GameObject activateRoot;
    [SerializeField, Reference("Popup/Root_Activate/ScrollRect")] private InfiniteScroll inboxList;
    [SerializeField, Reference("Popup/Root_Loading")] private GameObject loadingRoot;
    [SerializeField, Reference("Popup/Button_Close")] private Button closeButton;

    public void SetOnClickClose(Action onClick)
    {
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() =>
        {
            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Click));
            onClick?.Invoke();
        });
    }

    public void SetAsLoadingMode(bool isLoading)
    {
        activateRoot.SetActive(!isLoading);
        loadingRoot.SetActive(isLoading);
    }

    public void SetInboxList(IReadOnlyList<InboxItemData> inboxItems)
    {
        inboxList.Clear();

        foreach (var item in inboxItems)
        {
            InboxScrollItemSlotData slotData = new();
            slotData.Title = item.Title;
            slotData.Content = item.Content;
            inboxList.InsertData(slotData);
        }
    }
}