using NUnit.Framework;
using System;
using System.Security.Cryptography;

public struct UUID
{
    public ulong Value { get; private set; }

    public UUID(ulong value = 0)
    {
        Value = value;
    }

    public void Generate()
    {
        byte[] buffer = new byte[8];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(buffer);
        }

        Value = BitConverter.ToUInt64(buffer, 0);

        if (Value == 0)
        {
            Value++;
        }
    }

    public bool IsValid()
    {
        return Value != 0;
    }

    public static explicit operator ulong(UUID uuid)
    {
        return uuid.Value;
    }

    public static explicit operator UUID(ulong value)
    {
        return new UUID(value);
    }
}