using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason CannotParse = new("CannotParse");

    public static readonly Reason FieldValidationFailed = new("FieldValidationFailed");

    public static readonly Reason IdempotentParameterMismatchException = new("IdempotentParameterMismatchException");

    public static readonly Reason EventInOtherSession = new("EventInOtherSession");

    public static readonly Reason ResourceConflict = new("ResourceConflict");

    public TResult Match<TResult>(Func<TResult> onCannotParse,
        Func<TResult> onFieldValidationFailed,
        Func<TResult> onIdempotentParameterMismatchException,
        Func<TResult> onEventInOtherSession,
        Func<TResult> onResourceConflict,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CannotParse => onCannotParse(),
            _ when this == FieldValidationFailed => onFieldValidationFailed(),
            _ when this == IdempotentParameterMismatchException => onIdempotentParameterMismatchException(),
            _ when this == EventInOtherSession => onEventInOtherSession(),
            _ when this == ResourceConflict => onResourceConflict(),
            _ => otherwise(Value)
        };

    public void Match(Action onCannotParse,
        Action onFieldValidationFailed,
        Action onIdempotentParameterMismatchException,
        Action onEventInOtherSession,
        Action onResourceConflict,
        Action<string> otherwise)
    {
        if (this == CannotParse) onCannotParse();
        else if (this == FieldValidationFailed) onFieldValidationFailed();
        else if (this == IdempotentParameterMismatchException) onIdempotentParameterMismatchException();
        else if (this == EventInOtherSession) onEventInOtherSession();
        else if (this == ResourceConflict) onResourceConflict();
        else otherwise(Value);
    }
}
