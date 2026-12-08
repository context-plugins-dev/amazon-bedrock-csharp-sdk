using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AmazonBedrockKeystoneRuntimeServiceTagResource = new(
        "AmazonBedrockKeystoneRuntimeService.TagResource");

    public TResult Match<TResult>(Func<TResult> onAmazonBedrockKeystoneRuntimeServiceTagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonBedrockKeystoneRuntimeServiceTagResource => onAmazonBedrockKeystoneRuntimeServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonBedrockKeystoneRuntimeServiceTagResource, Action<string> otherwise)
    {
        if (this == AmazonBedrockKeystoneRuntimeServiceTagResource) onAmazonBedrockKeystoneRuntimeServiceTagResource();
        else otherwise(Value);
    }
}
