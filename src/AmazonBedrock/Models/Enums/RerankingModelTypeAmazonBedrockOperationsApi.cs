using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of reranking model to use. CUSTOM uses a specified model, MANAGED uses the service default. If not specified, defaults to MANAGED for managed embedding knowledge bases and NONE for custom embedding knowledge bases.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RerankingModelTypeAmazonBedrockOperationsApi>))]
public sealed class RerankingModelTypeAmazonBedrockOperationsApi : OpenStringEnum<RerankingModelTypeAmazonBedrockOperationsApi>
{
    private RerankingModelTypeAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly RerankingModelTypeAmazonBedrockOperationsApi Custom = new("CUSTOM");

    public static readonly RerankingModelTypeAmazonBedrockOperationsApi Managed = new("MANAGED");

    public static readonly RerankingModelTypeAmazonBedrockOperationsApi None = new("NONE");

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
