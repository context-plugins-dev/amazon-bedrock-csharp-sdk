using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The specific blockchain chain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Chain>))]
public sealed class Chain : OpenStringEnum<Chain>
{
    private Chain(string value) : base(value)
    {
    }

    public static readonly Chain Base = new("BASE");

    public static readonly Chain BaseSepolia = new("BASE_SEPOLIA");

    public static readonly Chain Ethereum = new("ETHEREUM");

    public static readonly Chain Solana = new("SOLANA");

    public static readonly Chain SolanaDevnet = new("SOLANA_DEVNET");

    public TResult Match<TResult>(Func<TResult> onBase,
        Func<TResult> onBaseSepolia,
        Func<TResult> onEthereum,
        Func<TResult> onSolana,
        Func<TResult> onSolanaDevnet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Base => onBase(),
            _ when this == BaseSepolia => onBaseSepolia(),
            _ when this == Ethereum => onEthereum(),
            _ when this == Solana => onSolana(),
            _ when this == SolanaDevnet => onSolanaDevnet(),
            _ => otherwise(Value)
        };

    public void Match(Action onBase,
        Action onBaseSepolia,
        Action onEthereum,
        Action onSolana,
        Action onSolanaDevnet,
        Action<string> otherwise)
    {
        if (this == Base) onBase();
        else if (this == BaseSepolia) onBaseSepolia();
        else if (this == Ethereum) onEthereum();
        else if (this == Solana) onSolana();
        else if (this == SolanaDevnet) onSolanaDevnet();
        else otherwise(Value);
    }
}
