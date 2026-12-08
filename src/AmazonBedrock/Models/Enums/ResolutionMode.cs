using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies how the resource target is resolved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolutionMode>))]
public sealed class ResolutionMode : OpenStringEnum<ResolutionMode>
{
    private ResolutionMode(string value) : base(value)
    {
    }

    public static readonly ResolutionMode Public = new("PUBLIC");

    public static readonly ResolutionMode InVpc = new("IN_VPC");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onInVpc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == InVpc => onInVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onInVpc, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == InVpc) onInVpc();
        else otherwise(Value);
    }
}
