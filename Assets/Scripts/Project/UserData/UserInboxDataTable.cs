using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class UserInboxDataTable : UserDataTable
{
    private List<InboxItemData> inboxItems = new();

    public IReadOnlyList<InboxItemData> InboxItems => inboxItems;

    public override void Clear()
    {
        inboxItems.Clear();
    }

    public override bool IsValid()
    {
        return false;
    }

    public override Task<bool> IsValidAsync()
    {
        return Task.FromResult(IsValid());
    }

    public override void Update()
    {
        // Synchronous update is not implemented
    }

    public override async Task UpdateAsync()
    {
        ReqInboxListPayload payload = new()
        {
            uuid = UUID
        };

        var response = await PP.NetSys.RequestToInboxService<ReqInboxListPayload, ResInboxListPayload>(payload);
        if (!response.success)
        {
            Logger.Error($"Failed to update inbox data table: {response.message}");
            return;
        }

        inboxItems.Clear();
        foreach (var netFormat in response.inbox_items)
        {
            var inboxData = new InboxItemData();
            inboxData.UUID = netFormat.uuid;
            inboxData.Title = netFormat.title;
            inboxData.Content = netFormat.content;
            inboxData.CreatedAt = Local.ParseDateTime(netFormat.created_at);
            inboxData.ExpiredAt = Local.ParseDateTime(netFormat.expired_at);
            inboxItems.Add(inboxData);
        }
    }
}