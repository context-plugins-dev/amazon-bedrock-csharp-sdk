using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the Provisioned Throughput.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockProvisionedModelThroughputApi>))]
public sealed class StatusAmazonBedrockProvisionedModelThroughputApi : OpenStringEnum<StatusAmazonBedrockProvisionedModelThroughputApi>
{
    private StatusAmazonBedrockProvisionedModelThroughputApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockProvisionedModelThroughputApi Creating = new("Creating");

    public static readonly StatusAmazonBedrockProvisionedModelThroughputApi InService = new("InService");

    public static readonly StatusAmazonBedrockProvisionedModelThroughputApi Updating = new("Updating");

    public static readonly StatusAmazonBedrockProvisionedModelThroughputApi Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onInService,
        Func<TResult> onUpdating,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == InService => onInService(),
            _ when this == Updating => onUpdating(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onInService,
        Action onUpdating,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == InService) onInService();
        else if (this == Updating) onUpdating();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
