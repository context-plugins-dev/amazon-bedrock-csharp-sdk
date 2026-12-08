using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type or category of the finding. This classifies the finding as an error, warning, recommendation, or informational message to help users understand the severity and nature of the issue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFinding>))]
public sealed class TypeFinding : OpenStringEnum<TypeFinding>
{
    private TypeFinding(string value) : base(value)
    {
    }

    public static readonly TypeFinding Valid = new("VALID");

    public static readonly TypeFinding Invalid = new("INVALID");

    public static readonly TypeFinding NotTranslatable = new("NOT_TRANSLATABLE");

    public static readonly TypeFinding AllowAll = new("ALLOW_ALL");

    public static readonly TypeFinding AllowNone = new("ALLOW_NONE");

    public static readonly TypeFinding DenyAll = new("DENY_ALL");

    public static readonly TypeFinding DenyNone = new("DENY_NONE");

    public TResult Match<TResult>(Func<TResult> onValid,
        Func<TResult> onInvalid,
        Func<TResult> onNotTranslatable,
        Func<TResult> onAllowAll,
        Func<TResult> onAllowNone,
        Func<TResult> onDenyAll,
        Func<TResult> onDenyNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Valid => onValid(),
            _ when this == Invalid => onInvalid(),
            _ when this == NotTranslatable => onNotTranslatable(),
            _ when this == AllowAll => onAllowAll(),
            _ when this == AllowNone => onAllowNone(),
            _ when this == DenyAll => onDenyAll(),
            _ when this == DenyNone => onDenyNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onValid,
        Action onInvalid,
        Action onNotTranslatable,
        Action onAllowAll,
        Action onAllowNone,
        Action onDenyAll,
        Action onDenyNone,
        Action<string> otherwise)
    {
        if (this == Valid) onValid();
        else if (this == Invalid) onInvalid();
        else if (this == NotTranslatable) onNotTranslatable();
        else if (this == AllowAll) onAllowAll();
        else if (this == AllowNone) onAllowNone();
        else if (this == DenyAll) onDenyAll();
        else if (this == DenyNone) onDenyNone();
        else otherwise(Value);
    }
}
