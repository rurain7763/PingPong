using System;
using System.Threading.Tasks;

public class PingPongAppDataSystem : AppDataSystem
{
    public ConstantsDataTable Constants { get; private set; }
    public CharacterDataTable Characters { get; private set; }
    public ItemDataTable Items { get; private set; }

    public override void OnAttach(AppManager appManager)
    {
        base.OnAttach(appManager);

        Constants = AddTable<ConstantsDataTable>();
        Characters = AddTable<CharacterDataTable>();
        Items = AddTable<ItemDataTable>();
    }

    public async Task UpdateEssentialDatas()
    {
        await UpdateTablesAsync(
            typeof(ConstantsDataTable),
            typeof(CharacterDataTable),
            typeof(ItemDataTable),
            typeof(LocalizationSystem)
        );
    }
}