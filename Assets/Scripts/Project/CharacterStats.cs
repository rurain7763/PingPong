public class HpStat : Stat
{
    public override string ToString()
    {
        return FinalValue.ToString("F0");
    }
}

public class StrStat : Stat
{
    public override string ToString()
    {
        return FinalValue.ToString("F1");
    }
}

public class DefStat : Stat
{
    public override string ToString()
    {
        return FinalValue.ToString("F0");
    }
}

public class CriticalRateStat : Stat
{
    public override string ToString()
    {
        return (FinalValue * 100f).ToString("F1") + "%";
    }
}

public class CriticalDamageStat : Stat
{
    public override string ToString()
    {
        return (FinalValue * 100f).ToString("F1") + "%";
    }
}

public class SpeedStat : Stat
{
    public override string ToString()
    {
        return FinalValue.ToString("F1");
    }
}


