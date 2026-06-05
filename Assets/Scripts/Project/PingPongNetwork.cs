using JetBrains.Annotations;
using MessagePack;
using System;
using System.Collections.Generic;

public enum ActionConstraintType : sbyte
{
    Input,
    Character,
    Ability,
};

public enum CombatActionType : sbyte
{
    NoAction,
    ActivateAbility,
};

public enum CombatActionResultType : sbyte
{
    Hit,
    BuffApplied,
};

public interface IActionConstraint
{
    NetCombatAction ToNetCombatAction();
}

[MessagePackObject(keyAsPropertyName: true)]
public class InputConstraint : IActionConstraint
{
    public bool allow { get; set; }

    public NetCombatAction ToNetCombatAction()
    {
        return new NetCombatAction()
        {
            type = (sbyte)ActionConstraintType.Input,
            data = MessagePackSerializer.Serialize(this)
        };
    }
}

[MessagePackObject(keyAsPropertyName: true)]
public class CharacterConstraint : IActionConstraint
{
    public List<ulong> visible_characters { get; set; }

    public NetCombatAction ToNetCombatAction()
    {
        return new NetCombatAction()
        {
            type = (sbyte)ActionConstraintType.Character,
            data = MessagePackSerializer.Serialize(this)
        };
    }
}

[MessagePackObject(keyAsPropertyName: true)]
public class AbilityConstraint : IActionConstraint
{
    public List<int> available_ability_indices { get; set; }

    public NetCombatAction ToNetCombatAction()
    {
        return new NetCombatAction()
        {
            type = (sbyte)ActionConstraintType.Ability,
            data = MessagePackSerializer.Serialize(this)
        };
    }
}

public interface ICombatAction
{
    NetCombatAction ToNetCombatAction();
}

[MessagePackObject(keyAsPropertyName: true)]
public class NoAction : ICombatAction
{
    public ulong actor_uuid { get; set; }

    public NetCombatAction ToNetCombatAction()
    {
        return new NetCombatAction()
        {
            type = (sbyte)CombatActionType.NoAction,
            data = MessagePackSerializer.Serialize(this)
        };
    }
}

[MessagePackObject(keyAsPropertyName: true)]
public class ActivateAbilityAction : ICombatAction
{
    public ulong actor_uuid { get; set; }
    public int ability_index { get; set; }
    public ulong target_uuid { get; set; }

    public NetCombatAction ToNetCombatAction()
    {
        return new NetCombatAction()
        {
            type = (sbyte)CombatActionType.ActivateAbility,
            data = MessagePackSerializer.Serialize(this)
        };
    }
}

public interface ICombatActionResult
{
    NetCombatActionResult ToNetCombatActionResult();
}

[MessagePackObject(keyAsPropertyName: true)]
public class HitResult : ICombatActionResult
{
    public ulong target_uuid { get; set; }
    public List<NetDamage> damages { get; set; }

    public NetCombatActionResult ToNetCombatActionResult()
    {
        return new NetCombatActionResult()
        {
            type = (sbyte)CombatActionResultType.Hit,
            data = MessagePackSerializer.Serialize(this)
        };
    }
}

[MessagePackObject(keyAsPropertyName: true)]
public class BuffAppliedResult : ICombatActionResult
{
    public ulong target_uuid { get; set; }
    public NetBuff buff { get; set; }

    public NetCombatActionResult ToNetCombatActionResult()
    {
        return new NetCombatActionResult()
        {
            type = (sbyte)CombatActionResultType.BuffApplied,
            data = MessagePackSerializer.Serialize(this)
        };
    }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetDamage
{
    public float amount { get; set; }
    public bool is_critical { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetStat
{
    public byte type { get; set; }
    public float base_value { get; set; }
};

[MessagePackObject(keyAsPropertyName: true)]
public struct NetCharacterData
{
    public uint id { get; set; }
    public string name { get; set; }
    public float hp { get; set; }
    public float str { get; set; }
    public float def { get; set; }
    public float critical_rate { get; set; }
    public float critical_damage { get; set; }
    public float speed { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetUserHeroData
{
    public uint character_id { get; set; }
    public uint level { get; set; }
    public ulong exp { get; set; }
    public byte stars { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetCharacter
{
    public ulong uuid { get; set; }
    public uint id { get; set; }

    public float current_health { get; set; }
    public List<NetStat> stats { get; set; }
};

[MessagePackObject(keyAsPropertyName: true)]
public struct NetActionConstraint
{
    public sbyte type { get; set; }
    public byte[] data { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetCombatReadiness
{
    public ulong character_uuid { get; set; } // temporary unique identifier for this combat
    public uint character_id { get; set; }
    public float value { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetCombatAction
{
    public sbyte type { get; set; }
    public byte[] data { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetCombatActionResult
{
    public sbyte type { get; set; }
    public byte[] data { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetBuff
{
    public int type { get; set; }
    public byte[] data { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct NetInboxItemData
{
    public ulong uuid { get; set; }
    public string title { get; set; }
    public string content { get; set; }
    public string created_at { get; set; }
    public string expired_at { get; set; }
}

public enum PacketID : short
{
    ReqLogin,
    ResLogin,
    ReqSignUp,
    ResSignUp,
    ReqUserInfo,
    ResUserInfo,
    ReqUserGoods,
    ResUserGoods,
    ReqCharacterDatas,
    ResCharacterDatas,
    ReqUserHeroDatas,
    ResUserHeroDatas,
    ReqLoginChat,
    ResLoginChat,
    ReqFindMatch,
    ResFindMatch,
    ReqCancelFindMatch,
    ResCancelFindMatch,
    ReqJoinMatch,
    ResJoinMatch,
    ReqTurnPermission,
    ResTurnPermission,
    ReqSpawnCharacter,
    ResSpawnCharacter,
    EventSyncSpawnCharacter,
    ReqCombatReadinesses,
    ResCombatReadinesses,
    ReqCombatActionPermission,
    ResCombatActionPermission,
    ReqCombatAction,
    ResCombatAction,
    EventCombatAction,
    ReqTurnEnd,
    ResTurnEnd,
    EventMatchEnd,
    ReqJoinChatRoom,
    ResJoinChatRoom,
    ReqLeaveChatRoom,
    ResLeaveChatRoom,
    ReqChatMessage,
    ResChatMessage,
    EventChatMessage,
    ReqInboxList,
    ResInboxList,
    ReqConfirmInboxItem,
    ResConfirmInboxItem,
}

public interface IPacketPayload
{
    PacketID PacketID { get; }
}

public interface IPacketResponsePayload
{
    bool success { get; set; }
    string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqLoginPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqLogin;

    public string username { get; set; }
    public string password { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResLoginPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResLogin;

    public bool success { get; set; }
    public ulong uuid { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqSignUpPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqSignUp;

    public string username { get; set; }
    public string password { get; set; }
    public string nickname { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResSignUpPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResSignUp;

    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqUserInfoPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqUserInfo;

    public ulong uuid { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResUserInfoPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResUserInfo;

    public bool success { get; set; }
    public string message { get; set; }
    public ulong uuid { get; set; }
    public string nickname { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqUserGoodsPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqUserGoods;

    public ulong uuid { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResUserGoodsPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResUserGoods;

    public bool success { get; set; }
    public string message { get; set; }
    public ulong golds { get; set; }
    public ulong gems { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqCharacterDatasPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqCharacterDatas;
    public byte reserved { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResCharacterDatasPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResCharacterDatas;

    public bool success { get; set; }
    public string message { get; set; }
    public List<NetCharacterData> character_datas { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqUserHeroDatasPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqUserHeroDatas;

    public ulong uuid { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResUserHeroDatasPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResUserHeroDatas;

    public bool success { get; set; }
    public string message { get; set; }
    public List<NetUserHeroData> hero_datas { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqFindMatchPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqFindMatch;

    public int reserved { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResFindMatchPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResFindMatch;

    public bool success { get; set; }
    public string message { get; set; }

    public int match_id { get; set; }

    public sbyte team_side { get; set; }

    public ulong opponent_uuid { get; set; }
    public string opponent_nickname { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqCancelFindMatchPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqCancelFindMatch;

    public int reserved { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResCancelFindMatchPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResCancelFindMatch;

    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqJoinMatchPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqJoinMatch;

    public int match_id { get; set; }
    public ulong uuid { get; set; }
    public sbyte team_side { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResJoinMatchPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResJoinMatch;

    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqTurnPermissionPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqTurnPermission;

    public int match_id { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResTurnPermissionPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResTurnPermission;

    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqSpawnCharacterPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqSpawnCharacter;

    public int match_id { get; set; }
    public uint character_id { get; set; }
    public int spawn_index { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResSpawnCharacterPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResSpawnCharacter;

    public bool success { get; set; }
    public string message { get; set; }

    public NetCharacter character { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct EventSyncSpawnCharacterPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.EventSyncSpawnCharacter;

    public int spawn_index { get; set; }
    public NetCharacter character { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqCombatReadinessesPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqCombatReadinesses;

    public int match_id;
};

[MessagePackObject(keyAsPropertyName: true)]
public struct ResCombatReadinessesPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResCombatReadinesses;

    public bool success { get; set; }
    public string message { get; set; }

    public List<NetCombatReadiness> readinesses { get; set; }
};

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqCombatActionPermissionPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqCombatActionPermission;

    public int match_id { get; set; }
    public ulong actor_uuid { get; set; }
};

[MessagePackObject(keyAsPropertyName: true)]
public struct ResCombatActionPermissionPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResCombatActionPermission;

    public bool success { get; set; }
    public string message { get; set; }
    public List<NetActionConstraint> constraints { get; set; }
};

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqCombatActionPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqCombatAction;
    
    public int match_id { get; set; }
    public NetCombatAction action { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResCombatActionPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResCombatAction;
    
    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct EventCombatActionPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.EventCombatAction;

    public NetCombatAction action { get; set; }
    public List<NetCombatActionResult> results { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqTurnEndPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqTurnEnd;

    public int match_id { get; set; }
};

[MessagePackObject(keyAsPropertyName: true)]
public struct ResTurnEndPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResTurnEnd;

    public bool success { get; set; }
    public string message { get; set; }
};

[MessagePackObject(keyAsPropertyName: true)]
public struct EventMatchEndPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.EventMatchEnd;

    public byte result { get; set; }
    public byte reason { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqLoginChatPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqLoginChat;

    public ulong uuid { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResLoginChatPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResLoginChat;

    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqJoinChatRoomPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqJoinChatRoom;

    public int roomid { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResJoinChatRoomPayload : IPacketPayload, IPacketResponsePayload
{
    private const int MAX_HISTORY_SIZE = 20;

    public PacketID PacketID => PacketID.ResJoinChatRoom;

    public bool success { get; set; }
    public string message { get; set; }
    public int history_count { get; set; }
    public string[] history { get; set; }

    public ReadOnlySpan<string> GetHistorySpan()
    {
        return new ReadOnlySpan<string>(history, 0, history_count);
    }

    public ResJoinChatRoomPayload(bool success = false, int historyCount = 0, string message = "")
    {
        this.success = success;
        this.message = message;
        history_count = historyCount;
        history = new string[MAX_HISTORY_SIZE];
    }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqLeaveChatRoomPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqLeaveChatRoom;

    public int roomid { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResLeaveChatRoomPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResLeaveChatRoom;

    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqChatMessagePayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqChatMessage;

    public int roomid { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResChatMessagePayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResChatMessage;

    public bool success { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct EventChatMessagePayload : IPacketPayload
{
    public PacketID PacketID => PacketID.EventChatMessage;

    public int roomid { get; set; }
    public string message { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqInboxListPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqInboxList;

    public ulong uuid { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResInboxListPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResInboxList;

    public bool success { get; set; }
    public string message { get; set; }
    public List<NetInboxItemData> inbox_items { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ReqConfirmInboxItemPayload : IPacketPayload
{
    public PacketID PacketID => PacketID.ReqConfirmInboxItem;

    public ulong uuid { get; set; }
    public ulong inbox_item_id { get; set; }
}

[MessagePackObject(keyAsPropertyName: true)]
public struct ResConfirmInboxItemPayload : IPacketPayload, IPacketResponsePayload
{
    public PacketID PacketID => PacketID.ResConfirmInboxItem;

    public bool success { get; set; }
    public string message { get; set; }
}