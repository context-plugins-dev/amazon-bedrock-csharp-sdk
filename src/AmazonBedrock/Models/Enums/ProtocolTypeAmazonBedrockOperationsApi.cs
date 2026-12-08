using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The application protocol that the passthrough target implements. This value is required for passthrough targets: MCP - The Model Context Protocol. A2A - The Agent-to-Agent protocol. INFERENCE - The protocol for routing requests to a large language model (LLM) provider. CUSTOM - A custom application protocol.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolTypeAmazonBedrockOperationsApi>))]
public sealed class ProtocolTypeAmazonBedrockOperationsApi : OpenStringEnum<ProtocolTypeAmazonBedrockOperationsApi>
{
    private ProtocolTypeAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly ProtocolTypeAmazonBedrockOperationsApi Mcp = new("MCP");

    public static readonly ProtocolTypeAmazonBedrockOperationsApi A2A = new("A2A");

    public static readonly ProtocolTypeAmazonBedrockOperationsApi Inference = new("INFERENCE");

    public static readonly ProtocolTypeAmazonBedrockOperationsApi Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onMcp,
        Func<TResult> onA2A,
        Func<TResult> onInference,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ when this == A2A => onA2A(),
            _ when this == Inference => onInference(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action onA2A, Action onInference, Action onCustom, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else if (this == A2A) onA2A();
        else if (this == Inference) onInference();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
