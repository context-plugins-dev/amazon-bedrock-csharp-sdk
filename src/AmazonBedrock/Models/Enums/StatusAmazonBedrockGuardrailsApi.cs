using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockGuardrailsApi>))]
public sealed class StatusAmazonBedrockGuardrailsApi : OpenStringEnum<StatusAmazonBedrockGuardrailsApi>
{
    private StatusAmazonBedrockGuardrailsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockGuardrailsApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockGuardrailsApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockGuardrailsApi Versioning = new("VERSIONING");

    public static readonly StatusAmazonBedrockGuardrailsApi Ready = new("READY");

    public static readonly StatusAmazonBedrockGuardrailsApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockGuardrailsApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onVersioning,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Versioning => onVersioning(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onVersioning,
        Action onReady,
        Action onFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Versioning) onVersioning();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
