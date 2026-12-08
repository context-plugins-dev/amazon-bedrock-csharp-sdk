using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Mode for redacting detected PII
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RedactionMaskMode>))]
public sealed class RedactionMaskMode : OpenStringEnum<RedactionMaskMode>
{
    private RedactionMaskMode(string value) : base(value)
    {
    }

    public static readonly RedactionMaskMode Pii = new("PII");

    public static readonly RedactionMaskMode EntityType = new("ENTITY_TYPE");

    public TResult Match<TResult>(Func<TResult> onPii, Func<TResult> onEntityType, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pii => onPii(),
            _ when this == EntityType => onEntityType(),
            _ => otherwise(Value)
        };

    public void Match(Action onPii, Action onEntityType, Action<string> otherwise)
    {
        if (this == Pii) onPii();
        else if (this == EntityType) onEntityType();
        else otherwise(Value);
    }
}
