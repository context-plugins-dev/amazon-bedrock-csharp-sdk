using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntityType>))]
public sealed class EntityType : OpenStringEnum<EntityType>
{
    private EntityType(string value) : base(value)
    {
    }

    public static readonly EntityType Vocabulary = new("VOCABULARY");

    public TResult Match<TResult>(Func<TResult> onVocabulary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vocabulary => onVocabulary(),
            _ => otherwise(Value)
        };

    public void Match(Action onVocabulary, Action<string> otherwise)
    {
        if (this == Vocabulary) onVocabulary();
        else otherwise(Value);
    }
}
