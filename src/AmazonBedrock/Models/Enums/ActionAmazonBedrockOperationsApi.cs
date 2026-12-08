using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action taken by the guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAmazonBedrockOperationsApi>))]
public sealed class ActionAmazonBedrockOperationsApi : OpenStringEnum<ActionAmazonBedrockOperationsApi>
{
    private ActionAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly ActionAmazonBedrockOperationsApi Intervened = new("INTERVENED");

    public static readonly ActionAmazonBedrockOperationsApi None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onIntervened, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Intervened => onIntervened(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onIntervened, Action onNone, Action<string> otherwise)
    {
        if (this == Intervened) onIntervened();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
