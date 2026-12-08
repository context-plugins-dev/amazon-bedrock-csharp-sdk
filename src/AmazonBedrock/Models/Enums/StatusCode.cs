using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// A reason code for a capacity provider that is not in the READY state. Use this code for programmatic error handling.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode ValidationError = new("VALIDATION_ERROR");

    public static readonly StatusCode QuotaExceeded = new("QUOTA_EXCEEDED");

    public static readonly StatusCode Throttled = new("THROTTLED");

    public static readonly StatusCode InternalServerException = new("INTERNAL_SERVER_EXCEPTION");

    public TResult Match<TResult>(Func<TResult> onValidationError,
        Func<TResult> onQuotaExceeded,
        Func<TResult> onThrottled,
        Func<TResult> onInternalServerException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ValidationError => onValidationError(),
            _ when this == QuotaExceeded => onQuotaExceeded(),
            _ when this == Throttled => onThrottled(),
            _ when this == InternalServerException => onInternalServerException(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidationError,
        Action onQuotaExceeded,
        Action onThrottled,
        Action onInternalServerException,
        Action<string> otherwise)
    {
        if (this == ValidationError) onValidationError();
        else if (this == QuotaExceeded) onQuotaExceeded();
        else if (this == Throttled) onThrottled();
        else if (this == InternalServerException) onInternalServerException();
        else otherwise(Value);
    }
}
