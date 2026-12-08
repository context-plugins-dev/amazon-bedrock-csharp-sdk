using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of this payment instrument.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockPaymentsApi>))]
public sealed class StatusAmazonBedrockPaymentsApi : OpenStringEnum<StatusAmazonBedrockPaymentsApi>
{
    private StatusAmazonBedrockPaymentsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockPaymentsApi Initiated = new("INITIATED");

    public static readonly StatusAmazonBedrockPaymentsApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockPaymentsApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockPaymentsApi Deleted = new("DELETED");

    public static readonly StatusAmazonBedrockPaymentsApi Blocked = new("BLOCKED");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onDeleted,
        Func<TResult> onBlocked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Deleted => onDeleted(),
            _ when this == Blocked => onBlocked(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onActive,
        Action onFailed,
        Action onDeleted,
        Action onBlocked,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Deleted) onDeleted();
        else if (this == Blocked) onBlocked();
        else otherwise(Value);
    }
}
