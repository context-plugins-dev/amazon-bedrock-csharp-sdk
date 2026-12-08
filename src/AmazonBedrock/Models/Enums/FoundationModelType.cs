using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of foundation model to use. CUSTOM uses a specified model, MANAGED uses the service default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FoundationModelType>))]
public sealed class FoundationModelType : OpenStringEnum<FoundationModelType>
{
    private FoundationModelType(string value) : base(value)
    {
    }

    public static readonly FoundationModelType Custom = new("CUSTOM");

    public static readonly FoundationModelType Managed = new("MANAGED");

    public TResult Match<TResult>(Func<TResult> onCustom, Func<TResult> onManaged, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Custom => onCustom(),
            _ when this == Managed => onManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustom, Action onManaged, Action<string> otherwise)
    {
        if (this == Custom) onCustom();
        else if (this == Managed) onManaged();
        else otherwise(Value);
    }
}
