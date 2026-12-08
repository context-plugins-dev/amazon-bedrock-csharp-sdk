using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of concurrency to use for parallel node execution. Specify one of the following options: Automatic - Amazon Bedrock determines which nodes can be executed in parallel based on the flow definition and its dependencies. Manual - You specify which nodes can be executed in parallel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFlowAliasConcurrencyConfiguration>))]
public sealed class TypeFlowAliasConcurrencyConfiguration : OpenStringEnum<TypeFlowAliasConcurrencyConfiguration>
{
    private TypeFlowAliasConcurrencyConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeFlowAliasConcurrencyConfiguration Automatic = new("Automatic");

    public static readonly TypeFlowAliasConcurrencyConfiguration Manual = new("Manual");

    public TResult Match<TResult>(Func<TResult> onAutomatic, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onManual, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
