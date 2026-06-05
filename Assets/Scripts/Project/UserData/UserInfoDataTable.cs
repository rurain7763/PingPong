using System;
using System.Threading.Tasks;

public class UserInfoDataTable : UserDataTable
{
    public string NickName { get; private set; } = "Unknown";

    bool initialized = false;

    public override void Clear()
    {
        NickName = "Guest";
        initialized = false;
    }

    public override bool IsValid()
    {
        return initialized;
    }

    public override async Task<bool> IsValidAsync()
    {
        return await Task.FromResult(initialized);
    }

    public override void Update()
    {
        try
        {
            ReqUserInfoPayload reqPayload = new ReqUserInfoPayload()
            {
                uuid = UUID,
            };

            var task = Task.Run(() =>
            {
                return PP.NetSys.RequestToMainService<ReqUserInfoPayload, ResUserInfoPayload>(reqPayload).GetAwaiter().GetResult();
            });

            var response = task.Result;

            if (response.success)
            {
                UUID = response.uuid;
                NickName = response.nickname;

                initialized = true;
            }
            else
            {
                Logger.Error($"UserInfoDataTable Update Failed: {response.message}");
            }
        }
        catch (AggregateException ae)
        {
            foreach (var e in ae.InnerExceptions)
            {
                Logger.Error($"UserInfoDataTable Update Error: {e.Message}");
            }
        }
    }

    public override async Task UpdateAsync()
    {
        ReqUserInfoPayload reqPayload = new ReqUserInfoPayload()
        {
            uuid = UUID,
        };

        var reponse = await PP.NetSys.RequestToMainService<ReqUserInfoPayload, ResUserInfoPayload>(reqPayload);

        UUID = reponse.uuid;
        NickName = reponse.nickname;

        initialized = true;
    }
}