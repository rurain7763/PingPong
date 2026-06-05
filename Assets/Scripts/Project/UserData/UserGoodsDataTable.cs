using System;
using System.Threading.Tasks;

public class UserGoodsDataTable : UserDataTable
{
    public ulong Golds
    {
        get => golds;
        private set
        {
            if (golds != value)
            {
                golds = value;
            }
        }
    }

    public ulong Gems
    {
        get => gems;
        private set
        {
            if (gems != value)
            {
                gems = value;
            }
        }
    }

    private ulong golds = 0;
    private ulong gems = 0;

    public override void Clear()
    {
        Golds = 0;
        Gems = 0;
    }

    public override async Task UpdateAsync()
    {
        ReqUserGoodsPayload reqPayload = new()
        {
            uuid = UUID,
        };

        var response = await PP.NetSys.RequestToMainService<ReqUserGoodsPayload, ResUserGoodsPayload>(reqPayload);
        if (response.success)
        {
            Golds = response.golds;
            Gems = response.gems;
        }
    }
}