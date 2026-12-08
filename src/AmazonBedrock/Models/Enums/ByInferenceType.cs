using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ByInferenceType>))]
public sealed class ByInferenceType : OpenStringEnum<ByInferenceType>
{
    private ByInferenceType(string value) : base(value)
    {
    }

    public static readonly ByInferenceType OnDemand = new("ON_DEMAND");

    public static readonly ByInferenceType Provisioned = new("PROVISIONED");

    public TResult Match<TResult>(Func<TResult> onOnDemand,
        Func<TResult> onProvisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Provisioned => onProvisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onProvisioned, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Provisioned) onProvisioned();
        else otherwise(Value);
    }
}
