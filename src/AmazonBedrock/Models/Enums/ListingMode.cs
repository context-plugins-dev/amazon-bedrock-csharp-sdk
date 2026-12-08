using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The listing mode for the MCP server target configuration. MCP resources for default targets are cached at the control plane for faster access. MCP resources for dynamic targets will be dynamically retrieved when listing tools.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ListingMode>))]
public sealed class ListingMode : OpenStringEnum<ListingMode>
{
    private ListingMode(string value) : base(value)
    {
    }

    public static readonly ListingMode Default = new("DEFAULT");

    public static readonly ListingMode Dynamic = new("DYNAMIC");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onDynamic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Dynamic => onDynamic(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onDynamic, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Dynamic) onDynamic();
        else otherwise(Value);
    }
}
