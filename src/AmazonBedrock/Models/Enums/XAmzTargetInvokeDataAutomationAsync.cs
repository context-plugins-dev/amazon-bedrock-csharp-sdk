using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInvokeDataAutomationAsync>))]
public sealed class XAmzTargetInvokeDataAutomationAsync : OpenStringEnum<XAmzTargetInvokeDataAutomationAsync>
{
    private XAmzTargetInvokeDataAutomationAsync(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInvokeDataAutomationAsync AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync = new(
        "AmazonBedrockKeystoneRuntimeService.InvokeDataAutomationAsync");

    public TResult Match<TResult>(Func<TResult> onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync => onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync, Action<string> otherwise)
    {
        if (this ==
            AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync) onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync();
        else otherwise(Value);
    }
}
