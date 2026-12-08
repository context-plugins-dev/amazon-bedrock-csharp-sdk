using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDataAutomationStatus>))]
public sealed class XAmzTargetGetDataAutomationStatus : OpenStringEnum<XAmzTargetGetDataAutomationStatus>
{
    private XAmzTargetGetDataAutomationStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDataAutomationStatus AmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus = new(
        "AmazonBedrockKeystoneRuntimeService.GetDataAutomationStatus");

    public TResult Match<TResult>(Func<TResult> onAmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus => onAmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus, Action<string> otherwise)
    {
        if (this ==
            AmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus) onAmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus();
        else otherwise(Value);
    }
}
