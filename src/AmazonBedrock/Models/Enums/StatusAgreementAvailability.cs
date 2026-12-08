using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Status of the agreement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAgreementAvailability>))]
public sealed class StatusAgreementAvailability : OpenStringEnum<StatusAgreementAvailability>
{
    private StatusAgreementAvailability(string value) : base(value)
    {
    }

    public static readonly StatusAgreementAvailability Available = new("AVAILABLE");

    public static readonly StatusAgreementAvailability Pending = new("PENDING");

    public static readonly StatusAgreementAvailability NotAvailable = new("NOT_AVAILABLE");

    public static readonly StatusAgreementAvailability Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onPending,
        Func<TResult> onNotAvailable,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Pending => onPending(),
            _ when this == NotAvailable => onNotAvailable(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onPending,
        Action onNotAvailable,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Pending) onPending();
        else if (this == NotAvailable) onNotAvailable();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
