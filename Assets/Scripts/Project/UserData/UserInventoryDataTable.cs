using System.Collections.Generic;
using System.Threading.Tasks;

public class UserInventoryDataTable : UserDataTable
{
    List<Equipment> equipments = new();

    bool initialized = false;

    public IReadOnlyList<Equipment> Equipments => equipments;

    public Equipment GetEquipmentBySerialNumber(ulong serialNumber)
    {
        return equipments.Find(equipment => equipment.SerialNumber == serialNumber);
    }

    public bool TryGetEquipmentBySerialNumber(ulong serialNumber, out Equipment equipment)
    {
        equipment = GetEquipmentBySerialNumber(serialNumber);
        return equipment != null;
    }

    public override void Clear()
    {
        equipments.Clear();

        initialized = false;
    }

    public override bool IsValid()
    {
        return initialized;
    }

    public override Task<bool> IsValidAsync()
    {
        return Task.FromResult(IsValid());
    }

    public override void Update()
    {
        // NOTE: this should be grab from server, but for test purpose, we just create some dummy data
        var itemDataTable = PP.AppDataSys.GetTable<ItemDataTable>();

        equipments.Clear();
        for (int i = 0; i < 20; i++)
        {
            int id = UnityEngine.Random.Range(0, 10);

            var equipmentData = itemDataTable.GetEquipmentData(id);

            var userEquipmentData = new UserEquipmentData()
            {
                ID = id,
                SerialNumber = Helper.GenerateSimpleSerialNumber(),
            };

            equipments.Add(new Equipment(equipmentData, userEquipmentData));
        }

        initialized = true;
    }

    public override Task UpdateAsync()
    {
        Update();

        return Task.CompletedTask;
    }

    public override void Upload()
    {
        // NOTE: this should upload to server, but for test purpose, we do nothing
    }

    public override Task UploadAsync()
    {
        Upload();
        return Task.CompletedTask;
    }
}