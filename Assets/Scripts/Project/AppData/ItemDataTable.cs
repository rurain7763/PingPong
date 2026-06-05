using NUnit.Framework;
using System.Threading.Tasks;

public class ItemDataTable : AppDataTable
{
    public const string EQUIPMENT_TABLE_PATH = "AppData/EquipmentDataTable";

    EquipmentData[] equipmentDatas;

    bool initialized = false;

    public EquipmentData GetEquipmentData(int id)
    {
        return System.Array.Find(equipmentDatas, data => data.ID == id);
    }

    public bool TryGetEquipmentData(int id, out EquipmentData equipmentData)
    {
        equipmentData = GetEquipmentData(id);
        return equipmentData != null;
    }

    public override void Clear()
    {
        equipmentDatas = new EquipmentData[0];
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

    public override Task<bool> IsValidAsync()
    {
        return Task.FromResult(IsValid());
    }

    public override void Update()
    {
        var csvDatas = CSVReader.Read(EQUIPMENT_TABLE_PATH);
        
        equipmentDatas = new EquipmentData[csvDatas.Count];
        for (int i = 0; i < csvDatas.Count; i++)
        {
            var row = csvDatas[i];

            EquipmentData data = new EquipmentData();
            data.ID = int.Parse(row["id"].ToString());
            data.Slot = (EquipmentSlot)System.Enum.Parse(typeof(EquipmentSlot), row["slot"].ToString());
            data.Rarity = (Rarity)System.Enum.Parse(typeof(Rarity), row["rarity"].ToString());
            data.Name = row["name"].ToString();

            var hpBV = Local.GetBonusValueFromString<HpStat>(row["hp"].ToString());
            if (hpBV != null)
            {
                data.BonusValues.Add(hpBV);
            }

            var strBV = Local.GetBonusValueFromString<StrStat>(row["str"].ToString());
            if (strBV != null)
            {
                data.BonusValues.Add(strBV);
            }

            var crBV = Local.GetBonusValueFromString<CriticalRateStat>(row["critical_rate"].ToString());
            if (crBV != null)
            {
                data.BonusValues.Add(crBV);
            }

            var spBV = Local.GetBonusValueFromString<SpeedStat>(row["speed"].ToString());
            if (spBV != null)
            {
                data.BonusValues.Add(spBV);
            }

            equipmentDatas[i] = data;
        }

        initialized = true;
    }

    public override Task UpdateAsync()
    {
        Update();
        return Task.CompletedTask;
    }
}