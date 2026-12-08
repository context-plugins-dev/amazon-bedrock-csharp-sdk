using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The failure mode that determines how the gateway handles requests when Amazon Web Services WAF is unreachable or times out. Valid values include: FAIL_CLOSE - The gateway blocks requests when Amazon Web Services WAF cannot be evaluated. FAIL_OPEN - The gateway allows requests when Amazon Web Services WAF cannot be evaluated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureMode>))]
public sealed class FailureMode : OpenStringEnum<FailureMode>
{
    private FailureMode(string value) : base(value)
    {
    }

    public static readonly FailureMode FailClose = new("FAIL_CLOSE");

    public static readonly FailureMode FailOpen = new("FAIL_OPEN");

    public TResult Match<TResult>(Func<TResult> onFailClose,
        Func<TResult> onFailOpen,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailClose => onFailClose(),
            _ when this == FailOpen => onFailOpen(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailClose, Action onFailOpen, Action<string> otherwise)
    {
        if (this == FailClose) onFailClose();
        else if (this == FailOpen) onFailOpen();
        else otherwise(Value);
    }
}
