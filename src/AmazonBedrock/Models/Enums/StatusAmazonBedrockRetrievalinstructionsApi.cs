using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Always INACTIVE on this response. The content review has not run when this call returns, so the resource is not yet usable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockRetrievalinstructionsApi>))]
public sealed class StatusAmazonBedrockRetrievalinstructionsApi : OpenStringEnum<StatusAmazonBedrockRetrievalinstructionsApi>
{
    private StatusAmazonBedrockRetrievalinstructionsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockRetrievalinstructionsApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockRetrievalinstructionsApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
