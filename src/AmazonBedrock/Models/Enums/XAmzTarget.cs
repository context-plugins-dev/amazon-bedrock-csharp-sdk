using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation = new(
        "AmazonBedrockKeystoneRuntimeService.InvokeDataAutomation");

    public TResult Match<TResult>(Func<TResult> onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation => onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation, Action<string> otherwise)
    {
        if (this ==
            AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation) onAmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation();
        else otherwise(Value);
    }
}
