using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The overall status of the endpoint in Amazon Bedrock Marketplace (e.g., ACTIVE, INACTIVE).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockMarketplaceModelApi>))]
public sealed class StatusAmazonBedrockMarketplaceModelApi : OpenStringEnum<StatusAmazonBedrockMarketplaceModelApi>
{
    private StatusAmazonBedrockMarketplaceModelApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockMarketplaceModelApi Registered = new("REGISTERED");

    public static readonly StatusAmazonBedrockMarketplaceModelApi IncompatibleEndpoint = new("INCOMPATIBLE_ENDPOINT");

    public TResult Match<TResult>(Func<TResult> onRegistered,
        Func<TResult> onIncompatibleEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registered => onRegistered(),
            _ when this == IncompatibleEndpoint => onIncompatibleEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistered, Action onIncompatibleEndpoint, Action<string> otherwise)
    {
        if (this == Registered) onRegistered();
        else if (this == IncompatibleEndpoint) onIncompatibleEndpoint();
        else otherwise(Value);
    }
}
