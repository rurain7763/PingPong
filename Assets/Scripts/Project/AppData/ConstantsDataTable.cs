using System.Threading.Tasks;

public class ConstantsDataTable : AppDataTable
{
    public const string TABLE_PATH = "AppData/ConstantsData";

    public float BallSpeed = 5f;
    public uint MaxScore = 5;
    public float PvpDuration = 180f;
    public uint MaxEquipmentInventorySize = 200;

    bool initialized = false;

    public override void Clear()
    {
        BallSpeed = 5f;
        MaxScore = 5;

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
        var csvDatas = CSVReader.Read(TABLE_PATH);
        
        foreach(var row in csvDatas)
        {
            if (row.TryGetValue("ball_speed", out var ballSpeed))
            {
                BallSpeed = System.Convert.ToSingle(ballSpeed);
            }

            if (row.TryGetValue("max_score", out var maxScore))
            {
                MaxScore = System.Convert.ToUInt32(maxScore);
            }

            if (row.TryGetValue("pvp_duration", out var pvpDuration))
            {
                PvpDuration = System.Convert.ToSingle(pvpDuration);
            }

            break;
        }

        initialized = true;
    }

    public override Task UpdateAsync()
    {
        Update();

        return Task.CompletedTask;
    }
}
