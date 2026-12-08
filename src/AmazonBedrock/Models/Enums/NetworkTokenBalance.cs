using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The blockchain network family (ETHEREUM or SOLANA).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTokenBalance>))]
public sealed class NetworkTokenBalance : OpenStringEnum<NetworkTokenBalance>
{
    private NetworkTokenBalance(string value) : base(value)
    {
    }

    public static readonly NetworkTokenBalance Ethereum = new("ETHEREUM");

    public static readonly NetworkTokenBalance Solana = new("SOLANA");

    public TResult Match<TResult>(Func<TResult> onEthereum, Func<TResult> onSolana, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ethereum => onEthereum(),
            _ when this == Solana => onSolana(),
            _ => otherwise(Value)
        };

    public void Match(Action onEthereum, Action onSolana, Action<string> otherwise)
    {
        if (this == Ethereum) onEthereum();
        else if (this == Solana) onSolana();
        else otherwise(Value);
    }
}
