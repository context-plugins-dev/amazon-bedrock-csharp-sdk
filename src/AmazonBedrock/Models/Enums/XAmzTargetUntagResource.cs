using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AmazonBedrockKeystoneRuntimeServiceUntagResource = new(
        "AmazonBedrockKeystoneRuntimeService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAmazonBedrockKeystoneRuntimeServiceUntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonBedrockKeystoneRuntimeServiceUntagResource => onAmazonBedrockKeystoneRuntimeServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonBedrockKeystoneRuntimeServiceUntagResource, Action<string> otherwise)
    {
        if (this ==
            AmazonBedrockKeystoneRuntimeServiceUntagResource) onAmazonBedrockKeystoneRuntimeServiceUntagResource();
        else otherwise(Value);
    }
}
