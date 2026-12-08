using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated protocol type for the gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolTypeVariantBagima>))]
public sealed class ProtocolTypeVariantBagima : OpenStringEnum<ProtocolTypeVariantBagima>
{
    private ProtocolTypeVariantBagima(string value) : base(value)
    {
    }

    public static readonly ProtocolTypeVariantBagima Mcp = new("MCP");

    public TResult Match<TResult>(Func<TResult> onMcp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else otherwise(Value);
    }
}
