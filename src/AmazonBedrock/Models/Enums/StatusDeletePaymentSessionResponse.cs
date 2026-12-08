using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the deletion. Always DELETED for successful hard delete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeletePaymentSessionResponse>))]
public sealed class StatusDeletePaymentSessionResponse : OpenStringEnum<StatusDeletePaymentSessionResponse>
{
    private StatusDeletePaymentSessionResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeletePaymentSessionResponse Active = new("ACTIVE");

    public static readonly StatusDeletePaymentSessionResponse Expired = new("EXPIRED");

    public static readonly StatusDeletePaymentSessionResponse Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onExpired, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
