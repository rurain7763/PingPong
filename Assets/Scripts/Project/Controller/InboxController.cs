using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class InboxController : MonoBehaviour
{
    private InboxUI inboxUI;

    CancellationTokenSource cts;

    public void OpenInbox()
    {
        if (cts != null)
        {
            return;
        }

        cts = new CancellationTokenSource();

        inboxUI = PP.UISys.OpenPopup<InboxUI>();
        inboxUI.SetOnClickClose(CloseInbox);

        OpenInboxAsync().Forget();
    }

    private async UniTask OpenInboxAsync()
    {
        inboxUI.SetAsLoadingMode(true);

        await PP.UserDataSys.UpdateTablesAsync(typeof(UserInboxDataTable)).AsUniTask().AttachExternalCancellation(cts.Token);
        if (cts.IsCancellationRequested)
        {
            return;
        }

        var table = PP.UserDataSys.GetTable<UserInboxDataTable>();

        inboxUI.SetInboxList(table.InboxItems);
        inboxUI.SetAsLoadingMode(false);
    }

    public void CloseInbox()
    {
        cts?.Cancel();
        cts = null;
        inboxUI?.CloseThis();
    }
}