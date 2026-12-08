using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Choose CUSTOM to provide your own Bedrock embedding model ARN. Choose MANAGED to use a service-managed embedding model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EmbeddingModelType>))]
public sealed class EmbeddingModelType : OpenStringEnum<EmbeddingModelType>
{
    private EmbeddingModelType(string value) : base(value)
    {
    }

    public static readonly EmbeddingModelType Custom = new("CUSTOM");

    public static readonly EmbeddingModelType Managed = new("MANAGED");

    public TResult Match<TResult>(Func<TResult> onCustom, Func<TResult> onManaged, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Custom => onCustom(),
            _ when this == Managed => onManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustom, Action onManaged, Action<string> otherwise)
    {
        if (this == Custom) onCustom();
        else if (this == Managed) onManaged();
        else otherwise(Value);
    }
}
