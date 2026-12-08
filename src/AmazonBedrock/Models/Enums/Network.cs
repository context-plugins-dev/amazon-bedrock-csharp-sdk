using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The blockchain network for this embedded crypto wallet. Supported networks: ETHEREUM, SOLANA.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Network>))]
public sealed class Network : OpenStringEnum<Network>
{
    private Network(string value) : base(value)
    {
    }

    public static readonly Network Ethereum = new("ETHEREUM");

    public static readonly Network Solana = new("SOLANA");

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
