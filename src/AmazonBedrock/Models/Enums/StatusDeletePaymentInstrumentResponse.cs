using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the instrument after deletion. Always DELETED for successful soft delete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeletePaymentInstrumentResponse>))]
public sealed class StatusDeletePaymentInstrumentResponse : OpenStringEnum<StatusDeletePaymentInstrumentResponse>
{
    private StatusDeletePaymentInstrumentResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeletePaymentInstrumentResponse Initiated = new("INITIATED");

    public static readonly StatusDeletePaymentInstrumentResponse Active = new("ACTIVE");

    public static readonly StatusDeletePaymentInstrumentResponse Failed = new("FAILED");

    public static readonly StatusDeletePaymentInstrumentResponse Deleted = new("DELETED");

    public static readonly StatusDeletePaymentInstrumentResponse Blocked = new("BLOCKED");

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
