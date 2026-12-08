using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The listing mode for the target. MCP resources for DEFAULT targets are cached at the control plane for faster access. MCP resources for DYNAMIC targets are retrieved dynamically when listing tools.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ListingModeTargetSummary>))]
public sealed class ListingModeTargetSummary : OpenStringEnum<ListingModeTargetSummary>
{
    private ListingModeTargetSummary(string value) : base(value)
    {
    }

    public static readonly ListingModeTargetSummary Default = new("DEFAULT");

    public static readonly ListingModeTargetSummary Dynamic = new("DYNAMIC");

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
