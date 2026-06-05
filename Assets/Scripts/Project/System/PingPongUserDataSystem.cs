using System;
using System.Threading.Tasks;

public class PingPongUserDataSystem : UserDataSystem
{
    public UserSettingsDataTable Settings { get; private set; }
    public UserInfoDataTable Info { get; private set; }
    public UserInboxDataTable Inbox { get; private set; }
    public UserGoodsDataTable Goods { get; private set; }
    public UserPlayDataTable PlayData { get; private set; }
    public UserInventoryDataTable Inventory { get; private set; }
    public UserHeroDataTable Hero { get; private set; }

    public void SetCurrentUser(ulong uuid)
    {
        CurrentUUID = uuid;

        Settings = AddTable<UserSettingsDataTable>();
        Info = AddTable<UserInfoDataTable>();
        Inbox = AddTable<UserInboxDataTable>();
        Goods = AddTable<UserGoodsDataTable>();
        PlayData = AddTable<UserPlayDataTable>();
        Inventory = AddTable<UserInventoryDataTable>();
        Hero = AddTable<UserHeroDataTable>();
    }

    public async Task UpdateEssentialDatas()
    {
        await UpdateTablesAsync(
            typeof(UserSettingsDataTable),
            typeof(UserInfoDataTable),
            typeof(UserInboxDataTable),
            typeof(UserGoodsDataTable),
            typeof(UserPlayDataTable),
            typeof(UserHeroDataTable),
            typeof(UserInventoryDataTable)
        );
    }

    public async Task UpdatePvpDatas()
    {
        await UpdateTablesAsync(
            typeof(UserHeroDataTable)
        );
    }

    public async Task UpdatePvpOpponentDatas(ulong opponentUUID)
    {
        AddTable<UserHeroDataTable>(opponentUUID);

        await UpdateTablesAsync(
            typeof(UserHeroDataTable)
        );
    }

    public override Type[] GetDependecySystemTypes()
    {
        return new Type[]
        {
            typeof(PingPongNetworkSystem),
        };
    }
}