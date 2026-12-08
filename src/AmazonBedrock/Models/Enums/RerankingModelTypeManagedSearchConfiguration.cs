using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of reranking model to use when reranking results retrieved from the managed search. Use CUSTOM to specify a model, MANAGED to use the service default, or NONE to disable reranking.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RerankingModelTypeManagedSearchConfiguration>))]
public sealed class RerankingModelTypeManagedSearchConfiguration : OpenStringEnum<RerankingModelTypeManagedSearchConfiguration>
{
    private RerankingModelTypeManagedSearchConfiguration(string value) : base(value)
    {
    }

    public static readonly RerankingModelTypeManagedSearchConfiguration Custom = new("CUSTOM");

    public static readonly RerankingModelTypeManagedSearchConfiguration Managed = new("MANAGED");

    public static readonly RerankingModelTypeManagedSearchConfiguration None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onCustom,
        Func<TResult> onManaged,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Custom => onCustom(),
            _ when this == Managed => onManaged(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustom, Action onManaged, Action onNone, Action<string> otherwise)
    {
        if (this == Custom) onCustom();
        else if (this == Managed) onManaged();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
