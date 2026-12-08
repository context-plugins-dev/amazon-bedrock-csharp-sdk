using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the custom metadata field is searchable. Valid values: ENABLED – The field is searchable. DISABLED – The field is not searchable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Searchability>))]
public sealed class Searchability : OpenStringEnum<Searchability>
{
    private Searchability(string value) : base(value)
    {
    }

    public static readonly Searchability Enabled = new("ENABLED");

    public static readonly Searchability Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
