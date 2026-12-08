using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusEqualsAmazonBedrockProvisionedModelThroughputApi>))]
public sealed class StatusEqualsAmazonBedrockProvisionedModelThroughputApi : OpenStringEnum<StatusEqualsAmazonBedrockProvisionedModelThroughputApi>
{
    private StatusEqualsAmazonBedrockProvisionedModelThroughputApi(string value) : base(value)
    {
    }

    public static readonly StatusEqualsAmazonBedrockProvisionedModelThroughputApi Creating = new("Creating");

    public static readonly StatusEqualsAmazonBedrockProvisionedModelThroughputApi InService = new("InService");

    public static readonly StatusEqualsAmazonBedrockProvisionedModelThroughputApi Updating = new("Updating");

    public static readonly StatusEqualsAmazonBedrockProvisionedModelThroughputApi Failed = new("Failed");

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
