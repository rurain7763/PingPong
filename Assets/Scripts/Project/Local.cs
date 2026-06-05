using MessagePack;
using MessagePack.Formatters;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;

public enum SFX
{
    SwordClash,
    Click,
    Victory,
    Hooray,
    Equip,
    Beam,
    EnergyExplosion
}

public enum TeamSide
{
    A,
    B
}

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public enum EquipmentSlot
{
    Hat,
    Armor,
    Boots,
    Weapon,
    Shield,
    Accessory,
    Count
}

public enum MatchResult : byte
{
    Victory,
    Defeat,
    Draw
}

public enum MatchEndReason : byte
{
    TimeOut,
    AllOpponentsDefeated,
    AllAlliesDefeated,
    Surrender,
    ConnectionLost
}

public enum BuffType : uint
{
    DecreaseDefense,
    Poison,
    Taunt,
    Stun,
    IncreaseDefense,
    IncreaseStrength,
    ContinuousHeal,
    GiveBarrier,
}

public class CombatReadiness
{
    public Character Character;

    public float Value
    {
        get => readiness;
        set
        {
            if (readiness != value)
            {
                readiness = value;
                OnReadinessChanged?.Invoke();
            }
        }
    }

    float readiness;

    public event Action OnReadinessChanged;

    public static int Comparision(CombatReadiness a, CombatReadiness b)
    {
        int intReadinessA = (int)(a.Value * 100.0f);
        int intReadinessB = (int)(b.Value * 100.0f);

        int result = intReadinessA.CompareTo(intReadinessB);
        if (result == 0)
        {
            var speedStatA = a.Character.StatSystem.GetStat<SpeedStat>();
            var speedStatB = b.Character.StatSystem.GetStat<SpeedStat>();

            result = speedStatA.FinalValue.CompareTo(speedStatB.FinalValue);
            if (result == 0)
            {
                result = UnityEngine.Random.Range(0, 2) == 0 ? -1 : 1;
            }
        }

        return result;
    }
}

public class CharacterData
{
    public uint ID;
    public string Name;
    public float Hp;
    public float Strength;
    public float Defense;
    public float CriticalRate;
    public float CriticalDamage;
    public float Speed;
}

public class UserHeroData
{
    public uint ID;
    public uint Level;
    public ulong Exp;
    public byte Stars;
    public SerialNumber[] EquippedEquipmentSerialNumbers = new SerialNumber[(int)EquipmentSlot.Count];

    public bool IsEquipmentEquipped(EquipmentSlot slot)
    {
        return EquippedEquipmentSerialNumbers[(int)slot].IsValid();
    }

    public void SetEquippedEquipmentSerialNumber(EquipmentSlot slot, SerialNumber serialNumber)
    {
        EquippedEquipmentSerialNumbers[(int)slot] = serialNumber;
    }

    public SerialNumber GetEquippedEquipmentSerialNumber(EquipmentSlot slot)
    {
        return EquippedEquipmentSerialNumbers[(int)slot];
    }
}

public class EquipmentData
{
    public int ID;
    public EquipmentSlot Slot;
    public Rarity Rarity;
    public string Name;
    public List<BonusValue> BonusValues = new();
}

public class UserEquipmentData
{
    public int ID;
    public ulong SerialNumber;
}

public class InboxItemData
{
    public ulong UUID;
    public string Title;
    public string Content;
    public DateTime CreatedAt;
    public DateTime ExpiredAt;
}

public class Damage
{
    public Character Source;
    public Character Target;

    public float Amount;
    public bool IsCritical;
}

public class Heal
{
    public Character Source;
    public Character Target;

    public float Amount;
}

public class Barrier
{
    public Character Source;
    public Character Target;

    public float Amount;
}

public static class Local
{
    public const int GLOBAL_CHAT_ROOM_ID = 0;

    public const int SCENE_INDEX_TITLE = 0;
    public const int SCENE_LOBBY_INDEX = 1;
    public const int SCENE_INDEX_IN_GAME_PVP = 2;

    public const string BGM_TITLE = "BGM_Title";
    public const string BGM_LOBBY = "BGM_Lobby";
    public const string BGM_IN_GAME_PVP = "BGM_InGame_Pvp";

    public const string SPR_MUSIC_ON = "Icon_Music_on";
    public const string SPR_MUSIC_OFF = "Icon_Music_off";
    public const string SPR_SFX_ON = "Icon_SFX_on";
    public const string SPR_SFX_OFF = "Icon_SFX_off";

    public const int VAR_MAX_PVP_HERO_COUNT_PER_TEAM = 4;

    static IDGenerator packetIDGenerator = new();

    public static string GetSFXName(SFX sfx)
    {
        return $"SFX_{sfx}";
    }

    public static string GetCharacterPrefabName(uint id)
    {
        return $"Character_{id}";
    }

    public static string GetCharacterIconPath(uint id)
    {
        return $"Character_Sample_{id}";
    }

    public static string GetCharacterSkeletonData(uint id)
    {
        return $"Spine/SkeletonData_Character_{id}";
    }

    public static string GetAbilityIconPath(uint id)
    {
        return $"Ability_Icon_{id}";
    }

    public static string GetBuffIconPath(BuffType buffType)
    {
        return $"Buff_Icon_{buffType}";
    }

    public static string GetItemIconPath(int id)
    {
        return $"Item_Icon_{id}";
    }

    public static string GetStatIconPath(Type statType)
    {
        return $"Stat_Icon_{statType.Name}";
    }

    public static string GetItemFramePath(Rarity rarity)
    {
        return $"Item_Frame_{rarity}";
    }

    public static string GetStatName(Type statType)
    {
        // TODO: this may be return localized dictionary key instead of hardcoded string
        if (statType == typeof(HpStat))
        {
            return "Hp";
        }
        else if (statType == typeof(StrStat))
        {
            return "Str";
        }
        else if (statType == typeof(CriticalRateStat))
        {
            return "Critical Rate";
        }
        else if (statType == typeof(SpeedStat))
        {
            return "Speed";
        }

        return statType.Name;
    }

    public static string GetRarityName(Rarity rarity)
    {
        // TODO: this may be return localized dictionary key instead of hardcoded string
        return rarity.ToString();
    }

    public static UnityEngine.Color GetRarityColor(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return UnityEngine.Color.white;
            case Rarity.Uncommon:
                return UnityEngine.Color.green;
            case Rarity.Rare:
                return UnityEngine.Color.blue;
            case Rarity.Epic:
                return UnityEngine.Color.magenta;
            case Rarity.Legendary:
                return UnityEngine.Color.yellow;
            default:
                return UnityEngine.Color.white;
        }
    }

    public static BonusValue GetBonusValueFromString<T>(string str) where T : Stat
    {
        if (string.IsNullOrEmpty(str))
        {
            return null;
        }
        else if (str.EndsWith("%"))
        {
            str = str.Substring(0, str.Length - 1);

            float v = float.Parse(str) * 0.01f;

            return new BonusValue
            {
                StatType = typeof(T),
                Modifier = new TotalMultStatModifier(v)
            };
        }
        else
        {
            float v = float.Parse(str);

            return new BonusValue
            {
                StatType = typeof(T),
                Modifier = new AddStatModifier(v)
            };
        }
    }

    public static Packet GeneratePacketFromPayload<T>(T payload) where T : IPacketPayload
    {
        Packet packet = new Packet();
        try
        {
            byte[] payloadBytes = MessagePackSerializer.Serialize(payload);

            PacketHeader header = new PacketHeader()
            {
                packetId = (short)payload.PacketID,
                senderId = (int)packetIDGenerator.GenerateID() + 1, // senderId 0 is reserved for server
                packetSize = PacketHeader.SizeOf() + payloadBytes.Length,
            };

            packet.SetHeaderAndPayload(header, payloadBytes);
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"PacketGenerator.Generate Exception: {ex}");
            return null;
        }
        return packet;
    }

    public static T GeneratePayloadFromPacket<T>(Packet packet) where T : IPacketPayload
    {
        try
        {
            return MessagePackSerializer.Deserialize<T>(packet.GetPayload());
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"PacketGenerator.ExtractPayload Exception: {ex}");
            return default;
        }
    }

    public static IActionConstraint GenerateActionConstraintFromNetFormat(NetActionConstraint netActionConstraint)
    {
        IActionConstraint actionConstraint = null;

        ActionConstraintType constraintType = (ActionConstraintType)netActionConstraint.type;
        switch (constraintType)
        {
            case ActionConstraintType.Input: actionConstraint = MessagePackSerializer.Deserialize<InputConstraint>(netActionConstraint.data); break;
            case ActionConstraintType.Character: actionConstraint = MessagePackSerializer.Deserialize<CharacterConstraint>(netActionConstraint.data); break;
            case ActionConstraintType.Ability: actionConstraint = MessagePackSerializer.Deserialize<AbilityConstraint>(netActionConstraint.data); break;
        }

        return actionConstraint;
    }

    public static ICombatAction GenerateCombatActionFromNetFormat(NetCombatAction netCombatAction)
    {
        ICombatAction combatAction = null;

        CombatActionType actionType = (CombatActionType)netCombatAction.type;
        switch (actionType)
        {
            case CombatActionType.NoAction: combatAction = MessagePackSerializer.Deserialize<NoAction>(netCombatAction.data); break;
            case CombatActionType.ActivateAbility: combatAction = MessagePackSerializer.Deserialize<ActivateAbilityAction>(netCombatAction.data); break;
        }

        return combatAction;
    }

    public static ICombatActionResult GenerateCombatActionResultFromNetFormat(NetCombatActionResult netCombatActionResult)
    {
        ICombatActionResult combatActionResult = null;

        CombatActionResultType resultType = (CombatActionResultType)netCombatActionResult.type;
        switch (resultType)
        {
            case CombatActionResultType.Hit: combatActionResult = MessagePackSerializer.Deserialize<HitResult>(netCombatActionResult.data); break;
            case CombatActionResultType.BuffApplied: combatActionResult = MessagePackSerializer.Deserialize<BuffAppliedResult>(netCombatActionResult.data); break;
        }

        return combatActionResult;
    }

    public static Buff GenerateBuffFromNetFormat(NetBuff netBuff)
    {
        Buff buff = null;

        BuffType buffType = (BuffType)netBuff.type;
        switch (buffType)
        {
            case BuffType.IncreaseStrength: buff = MessagePackSerializer.Deserialize<IncreaseStrength>(netBuff.data); break;
            case BuffType.IncreaseDefense: buff = MessagePackSerializer.Deserialize<IncreaseDefense>(netBuff.data); break;
            case BuffType.DecreaseDefense: buff = MessagePackSerializer.Deserialize<DecreaseDefense>(netBuff.data); break;
            case BuffType.Stun: buff = MessagePackSerializer.Deserialize<Stun>(netBuff.data); break;
            case BuffType.Poison: buff = MessagePackSerializer.Deserialize<Poison>(netBuff.data); break;
            case BuffType.ContinuousHeal: buff = MessagePackSerializer.Deserialize<ContinuousHeal>(netBuff.data); break;
            case BuffType.GiveBarrier: buff = MessagePackSerializer.Deserialize<GiveBarrier>(netBuff.data); break;
            case BuffType.Taunt: buff = MessagePackSerializer.Deserialize<Taunt>(netBuff.data); break;
        }

        return buff;
    }

    public static void ParseChatMessage(string fullMessage, out ulong uuid, out string nickname, out string message)
    {
        uuid = 0;
        nickname = string.Empty;
        message = string.Empty;

        int index = 0;
        int start = 0;
        foreach (int end in fullMessage.AllIndexesOf("/"))
        {
            if (index == 0)
            {
                uuid = ulong.Parse(fullMessage.Substring(start, end - start));
            }
            else if (index == 1)
            {
                nickname = fullMessage.Substring(start, end - start);
            }

            ++index;
            start = end + 1;
        }

        if (start < fullMessage.Length)
        {
            message = fullMessage.Substring(start);
        }
    }

    public static DateTime ParseDateTime(string dateTimeStr)
    {
        const string format = "yyyy-MM-dd HH:mm:ss";

        // Example dateTimeStr: "%Y-%m-%d %H:%M:%S"
        if (DateTime.TryParseExact(dateTimeStr, format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out DateTime result))
        {
            return DateTime.SpecifyKind(result, DateTimeKind.Utc);
        }
        else
        {
            return DateTime.MinValue;
        }
    }
}