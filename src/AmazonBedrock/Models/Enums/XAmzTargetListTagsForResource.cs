using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AmazonBedrockKeystoneRuntimeServiceListTagsForResource = new(
        "AmazonBedrockKeystoneRuntimeService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAmazonBedrockKeystoneRuntimeServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonBedrockKeystoneRuntimeServiceListTagsForResource => onAmazonBedrockKeystoneRuntimeServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonBedrockKeystoneRuntimeServiceListTagsForResource, Action<string> otherwise)
    {
        if (this ==
            AmazonBedrockKeystoneRuntimeServiceListTagsForResource) onAmazonBedrockKeystoneRuntimeServiceListTagsForResource();
        else otherwise(Value);
    }
}
