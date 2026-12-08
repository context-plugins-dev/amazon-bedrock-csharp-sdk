using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies the processing tier type used for serving the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceTierAmazonBedrockInferenceApi>))]
public sealed class ServiceTierAmazonBedrockInferenceApi : OpenStringEnum<ServiceTierAmazonBedrockInferenceApi>
{
    private ServiceTierAmazonBedrockInferenceApi(string value) : base(value)
    {
    }

    public static readonly ServiceTierAmazonBedrockInferenceApi Priority = new("priority");

    public static readonly ServiceTierAmazonBedrockInferenceApi Default = new("default");

    public static readonly ServiceTierAmazonBedrockInferenceApi Flex = new("flex");

    public static readonly ServiceTierAmazonBedrockInferenceApi Reserved = new("reserved");

    public TResult Match<TResult>(Func<TResult> onPriority,
        Func<TResult> onDefault,
        Func<TResult> onFlex,
        Func<TResult> onReserved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Priority => onPriority(),
            _ when this == Default => onDefault(),
            _ when this == Flex => onFlex(),
            _ when this == Reserved => onReserved(),
            _ => otherwise(Value)
        };

    public void Match(Action onPriority, Action onDefault, Action onFlex, Action onReserved, Action<string> otherwise)
    {
        if (this == Priority) onPriority();
        else if (this == Default) onDefault();
        else if (this == Flex) onFlex();
        else if (this == Reserved) onReserved();
        else otherwise(Value);
    }
}
