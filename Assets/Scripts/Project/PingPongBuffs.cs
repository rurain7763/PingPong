using MessagePack;
using MessagePack.Formatters;
using System;

public abstract class PingPongBuff : Buff
{
    protected static class FormatterHelper
    {
        public static void SerializeBase(ref MessagePackWriter writer, PingPongBuff value)
        {
            writer.Write("id");
            writer.Write(value.ID);
            writer.Write("category");
            writer.Write((byte)value.Category);
            writer.Write("duration");
            writer.Write(value.Duration);
            writer.Write("stack_count");
            writer.Write(value.StackCount);
            writer.Write("uuid");
            writer.Write(value.UUID.Value);
        }

        public static void DeserializeBase<T>(ref MessagePackReader reader, ref T buff) where T : PingPongBuff
        {
            for (int i = 0; i < 5; i++)
            {
                var key = reader.ReadString();
                switch (key)
                {
                    case "id":
                        buff.ID = reader.ReadUInt32();
                        break;
                    case "category":
                        buff.Category = (BuffCategory)reader.ReadByte();
                        break;
                    case "duration":
                        buff.Duration = reader.ReadSingle();
                        break;
                    case "stack_count":
                        buff.StackCount = reader.ReadInt32();
                        break;
                    case "uuid":
                        buff.UUID = new UUID(reader.ReadUInt64());
                        break;
                    default:
                        throw new MessagePackSerializationException($"Unexpected key '{key}' in {typeof(T).Name} deserialization");
                }
            }
        }
    }

    public new Character Owner => base.Owner as Character;
    public UUID UUID { get; protected set; }
    public BuffType BuffType => (BuffType)ID;

    public PingPongBuff(BuffType buffType, BuffCategory category, int turn, int stackCount = 1, UUID uuid = new UUID())
		: base((uint)buffType, category, turn, stackCount)
	{
		if (uuid.IsValid())
		{
			UUID = uuid;
		}
		else
		{
			UUID = new UUID();
		}
	}
}

public class IncreaseStrength : PingPongBuff
{
	public class Formatter : IMessagePackFormatter<IncreaseStrength>
	{
        public void Serialize(ref MessagePackWriter writer, IncreaseStrength value, MessagePackSerializerOptions options)
        {
			if (value == null)
			{
				writer.WriteNil();
				return;
            }

			writer.WriteMapHeader(5);
            FormatterHelper.SerializeBase(ref writer, value);
        }

		public IncreaseStrength Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}

			var count = reader.ReadMapHeader();

			if (count != 5)
			{
				throw new MessagePackSerializationException($"Invalid map count for IncreaseStrength: {count}");
			}
			
			var buff = new IncreaseStrength();
			FormatterHelper.DeserializeBase(ref reader, ref buff);

			return buff;
        }
    }

    StatModifier _strModifier;

    public IncreaseStrength(int turn = -1)
		: base(BuffType.IncreaseStrength, BuffCategory.Positive, turn)
    {
	}

    public override void OnApply()
    {
		_strModifier = new TotalMultStatModifier(0.5f, Owner);
		
		var strStat = Owner.StatSystem.GetStat<StrStat>();
		strStat.AddModifier(_strModifier);
    }

    public override void OnExpire()
    {
		var strStat = Owner.StatSystem.GetStat<StrStat>();
		strStat.RemoveModifier(_strModifier);
    }

	public override bool CanHandleDuplicate(Buff newBuff)
	{
		return true;
	}

	public override void OnDuplicate(Buff newBuff)
	{
		Duration = Math.Max(Duration, newBuff.Duration);
    }
}

public class IncreaseDefense : PingPongBuff
{
    public class Formatter : IMessagePackFormatter<IncreaseDefense>
    {
        public void Serialize(ref MessagePackWriter writer, IncreaseDefense value, MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }

            writer.WriteMapHeader(5);
            FormatterHelper.SerializeBase(ref writer, value);
        }

        public IncreaseDefense Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            if (reader.TryReadNil())
            {
                return null;
            }

            var count = reader.ReadMapHeader();

            if (count != 5)
            {
                throw new MessagePackSerializationException($"Invalid map count for IncreaseDefense: {count}");
            }

            var buff = new IncreaseDefense();
            FormatterHelper.DeserializeBase(ref reader, ref buff);

            return buff;
        }
    }

    StatModifier _strModifier;

    public IncreaseDefense(int turn = -1)
        : base(BuffType.IncreaseDefense, BuffCategory.Positive, turn)
    {
    }

    public override void OnApply()
    {
        _strModifier = new CategoryTotalMultStatModifier<IncreaseDefense>(0.6f, Owner);

        var defStat = Owner.StatSystem.GetStat<DefStat>();
        defStat.AddModifier(_strModifier);
    }

    public override void OnExpire()
    {
        var defStat = Owner.StatSystem.GetStat<DefStat>();
        defStat.RemoveModifier(_strModifier);
    }

    public override bool CanHandleDuplicate(Buff newBuff)
    {
        return true;
    }

    public override void OnDuplicate(Buff newBuff)
    {
        Duration = Math.Max(Duration, newBuff.Duration);
    }
}

public class DecreaseDefense : PingPongBuff
{
    public class Formatter : IMessagePackFormatter<DecreaseDefense>
    {
        public void Serialize(ref MessagePackWriter writer, DecreaseDefense value, MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }

            writer.WriteMapHeader(5);
            FormatterHelper.SerializeBase(ref writer, value);
        }

        public DecreaseDefense Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            if (reader.TryReadNil())
            {
                return null;
            }

            var count = reader.ReadMapHeader();
            if (count != 5)
            {
                throw new MessagePackSerializationException($"Invalid map count for DecreaseDefense: {count}");
            }

            var buff = new DecreaseDefense();
            FormatterHelper.DeserializeBase(ref reader, ref buff);

            return buff;
        }
    }

    StatModifier _defModifier;

    public DecreaseDefense(int turn = -1)
        : base(BuffType.DecreaseDefense, BuffCategory.Negative, turn)
    {
    }

    public override void OnApply()
    {
        _defModifier = new CategoryTotalMultStatModifier<DecreaseDefense>(-0.7f, Owner);
        var defStat = Owner.StatSystem.GetStat<DefStat>();
        defStat.AddModifier(_defModifier);
    }

    public override void OnExpire()
    {
        var defStat = Owner.StatSystem.GetStat<DefStat>();
        defStat.RemoveModifier(_defModifier);
    }

    public override bool CanHandleDuplicate(Buff newBuff)
    {
        return true;
    }

    public override void OnDuplicate(Buff newBuff)
    {
        Duration = Math.Max(Duration, newBuff.Duration);
    }
}

public class Stun : PingPongBuff
{
    public class Formatter : IMessagePackFormatter<Stun>
    {
        public void Serialize(ref MessagePackWriter writer, Stun value, MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }
            writer.WriteMapHeader(5);
            FormatterHelper.SerializeBase(ref writer, value);
        }

        public Stun Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            if (reader.TryReadNil())
            {
                return null;
            }
            var count = reader.ReadMapHeader();
            if (count != 5)
            {
                throw new MessagePackSerializationException($"Invalid map count for Stun: {count}");
            }
            var buff = new Stun();
            FormatterHelper.DeserializeBase(ref reader, ref buff);
            return buff;
        }
    }

    public Stun(int turn = 1)
        : base(BuffType.Stun, BuffCategory.Negative, turn)
    {
    }

    public override void OnApply()
    {
        Owner.IsStunned.Value = true;
    }

    public override void OnExpire()
    {
        Owner.IsStunned.Value = false;
    }

    public override bool CanHandleDuplicate(Buff newBuff)
    {
        return true;
    }

    public override void OnDuplicate(Buff newBuff)
    {
        Duration = Math.Max(Duration, newBuff.Duration);
    }
}

public class Poison : PingPongBuff
{
    public class Formatter : IMessagePackFormatter<Poison>
    {
        public void Serialize(ref MessagePackWriter writer, Poison value, MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }
            writer.WriteMapHeader(5);
            FormatterHelper.SerializeBase(ref writer, value);
        }

        public Poison Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            if (reader.TryReadNil())
            {
                return null;
            }
            var count = reader.ReadMapHeader();
            if (count != 5)
            {
                throw new MessagePackSerializationException($"Invalid map count for Poison: {count}");
            }
            var buff = new Poison();
            FormatterHelper.DeserializeBase(ref reader, ref buff);
            return buff;
        }
    }

    public Poison(int stackCount = 1)
        : base(BuffType.Poison, BuffCategory.Negative, 1, stackCount)
    {
    }

    public override void OnTick()
    {
        HpStat hpStat = Owner.StatSystem.GetStat<HpStat>();

        Damage damage = new Damage
        {
            Target = Owner,
            Amount = MathF.Round(hpStat.FinalValue * (0.05f * StackCount)),
            IsCritical = false
        };

        Owner.TakeDamage(damage);
    }

    public override bool CanHandleDuplicate(Buff newBuff)
    {
        return true;
    }

    public override void OnDuplicate(Buff newBuff)
    {
        StackCount += newBuff.StackCount;
    }
}

public class ContinuousHeal : PingPongBuff
{
    public class Formatter : IMessagePackFormatter<ContinuousHeal>
    {
        public void Serialize(ref MessagePackWriter writer, ContinuousHeal value, MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }

            writer.WriteMapHeader(5);
            FormatterHelper.SerializeBase(ref writer, value);
        }

        public ContinuousHeal Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            if (reader.TryReadNil())
            {
                return null;
            }

            var count = reader.ReadMapHeader();
            if (count != 5)
            {
                throw new MessagePackSerializationException($"Invalid map count for ContinuousHeal: {count}");
            }

            var buff = new ContinuousHeal();
            FormatterHelper.DeserializeBase(ref reader, ref buff);

            return buff;
        }
    }
    public ContinuousHeal(int stackCount = 1)
        : base(BuffType.ContinuousHeal, BuffCategory.Positive, 1, stackCount)
    {
    }

    public override void OnTick()
    {
        HpStat hpStat = Owner.StatSystem.GetStat<HpStat>();
        Heal heal = new Heal
        {
            Target = Owner,
            Amount = MathF.Round(hpStat.FinalValue * 0.15f)
        };

        Owner.TakeHeal(heal);
    }
}

public class GiveBarrier : PingPongBuff
{
    public class Formatter : IMessagePackFormatter<GiveBarrier>
    {
        public void Serialize(ref MessagePackWriter writer, GiveBarrier value, MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }

            writer.WriteMapHeader(6);
            FormatterHelper.SerializeBase(ref writer, value);
            writer.Write("amount");
            writer.Write(value.amount);
        }

        public GiveBarrier Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            if (reader.TryReadNil())
            {
                return null;
            }
            var count = reader.ReadMapHeader();
            if (count != 6)
            {
                throw new MessagePackSerializationException($"Invalid map count for Barrier: {count}");
            }

            var buff = new GiveBarrier(0);
            FormatterHelper.DeserializeBase(ref reader, ref buff);

            for (int i = 0; i < count - 5; i++)
            {
                var key = reader.ReadString();
                switch (key)
                {
                    case "amount":
                        buff.amount = reader.ReadSingle();
                        break;
                    default:
                        throw new MessagePackSerializationException($"Unexpected key '{key}' in GiveBarrier deserialization");
                }
            }

            return buff;
        }
    }

    private float amount;

    public GiveBarrier(float amount, int turn = 3)
        : base(BuffType.GiveBarrier, BuffCategory.Positive, turn)
    {
        this.amount = amount;
    }

    public override void OnApply()
    {
        Owner.Barrier.Value = amount;
    }

    public override void OnExpire()
    {
        Owner.Barrier.Value = 0f;
    }

    public override bool CanHandleDuplicate(Buff newBuff)
    {
        return true;
    }

    public override void OnDuplicate(Buff newBuff)
    {
        var specializedBuff = newBuff as GiveBarrier;

        if (specializedBuff.amount > Owner.Barrier.Value)
        {
            amount = specializedBuff.amount;
            Owner.Barrier.Value = amount;
        }

        Duration = Math.Max(Duration, newBuff.Duration);
    }

    public override bool IsExpired()
    {
        return base.IsExpired() || Owner.Barrier.Value <= 0f;
    }
}

public class Taunt : PingPongBuff
{
    public class Formatter : IMessagePackFormatter<Taunt>
    {
        public void Serialize(ref MessagePackWriter writer, Taunt value, MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }

            writer.WriteMapHeader(6);
            FormatterHelper.SerializeBase(ref writer, value);

            var character = value.Source as Character;
            writer.Write("source_uuid");
            writer.Write(character.UUID);
        }

        public Taunt Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
        {
            if (reader.TryReadNil())
            {
                return null;
            }

            var count = reader.ReadMapHeader();
            if (count != 6)
            {
                throw new MessagePackSerializationException($"Invalid map count for Taunt: {count}");
            }

            var buff = new Taunt();
            FormatterHelper.DeserializeBase(ref reader, ref buff);

            for (int i = 0; i < count - 5; i++)
            {
                var key = reader.ReadString();
                switch (key)
                {
                    case "source_uuid":
                        var sourceUUID = reader.ReadUInt64();
                        var sourceCharacter = PP.InGameSys.GetCharacterByUUID(sourceUUID);
                        buff.Source = sourceCharacter;
                        break;
                    default:
                        throw new MessagePackSerializationException($"Unexpected key '{key}' in Taunt deserialization");
                }
            }

            return buff;
        }
    }

    public Taunt(int turn = 1)
        : base(BuffType.Taunt, BuffCategory.Negative, turn)
    {
    }

    public override bool CanHandleDuplicate(Buff newBuff)
    {
        return true;
    }

    public override void OnDuplicate(Buff newBuff)
    {
        Source = newBuff.Source;
        Duration = Math.Max(Duration, newBuff.Duration);
    }

    public override bool IsExpired()
    {
        var sourceCharacter = Source as Character;
        return base.IsExpired() || !sourceCharacter.IsAlive.Value;
    }
}