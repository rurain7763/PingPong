using System.Collections.Generic;
using System.Threading.Tasks;

public class CharacterDataTable : AppDataTable
{
    public const string TABLE_PATH = "AppData/CharacterDataTable";

    CharacterData[] characterDatas;

    public IReadOnlyList<CharacterData> CharacterDatas => characterDatas;

    bool initialized = false;

    public CharacterData GetCharacterData(uint id)
    {
        return System.Array.Find(characterDatas, data => data.ID == id);
    }

    public bool TryGetCharacterData(uint id, out CharacterData characterData)
    {
        characterData = GetCharacterData(id);
        return characterData != null;
    }

    public override void Clear()
    {
        characterDatas = new CharacterData[0];

        initialized = false;
    }

    public override bool IsValid()
    {
        if (!initialized)
        {
            return false;
        }

        return true;
    }

    public override async Task<bool> IsValidAsync()
    {
        return await Task.FromResult(IsValid());
    }

    public override void Update()
    {
        var csvDatas = CSVReader.Read(TABLE_PATH);

        characterDatas = new CharacterData[csvDatas.Count];
        for (int i = 0; i < csvDatas.Count; i++)
        {
            var row = csvDatas[i];

            CharacterData data = new CharacterData();
            
            data.ID = uint.Parse(row["id"].ToString());
            data.Name = row["name"].ToString();
            data.Hp = uint.Parse(row["hp"].ToString());
            data.Strength = float.Parse(row["str"].ToString());
            data.CriticalRate = float.Parse(row["critical_rate"].ToString());
            data.Speed = float.Parse(row["speed"].ToString());

            characterDatas[i] = data;
        }

        initialized = true;
    }

    public override async Task UpdateAsync()
    {
        ReqCharacterDatasPayload payload = new ReqCharacterDatasPayload();
        
        var response = await PP.NetSys.RequestToMainService<ReqCharacterDatasPayload, ResCharacterDatasPayload>(payload);
        if (response.success)
        {
            characterDatas = new CharacterData[response.character_datas.Count];
            for (int i = 0; i < response.character_datas.Count; i++)
            {
                var netData = response.character_datas[i];

                CharacterData data = new CharacterData();
                data.ID = netData.id;
                data.Name = netData.name;
                data.Hp = netData.hp;
                data.Strength = netData.str;
                data.Defense = netData.def;
                data.CriticalRate = netData.critical_rate;
                data.CriticalDamage = netData.critical_damage;
                data.Speed = netData.speed;

                characterDatas[i] = data;
            }

            initialized = true;
        }
        else
        {
            initialized = false;
        }
    }
}