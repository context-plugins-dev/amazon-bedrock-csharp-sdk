using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies how the payment connector was provisioned. Payment connectors that were created before this field was available return MANUAL. MANUAL - You provided the credential provider configurations, so you own the credentials. QUICK_CREATE - AgentCore provisioned the credential provider for you, so the credentials are service-managed and you can rotate them with RotatePaymentConnectorCredentials.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProvisionModeAmazonBedrockOperationsApi>))]
public sealed class ProvisionModeAmazonBedrockOperationsApi : OpenStringEnum<ProvisionModeAmazonBedrockOperationsApi>
{
    private ProvisionModeAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly ProvisionModeAmazonBedrockOperationsApi Manual = new("MANUAL");

    public static readonly ProvisionModeAmazonBedrockOperationsApi QuickCreate = new("QUICK_CREATE");

    public TResult Match<TResult>(Func<TResult> onManual,
        Func<TResult> onQuickCreate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manual => onManual(),
            _ when this == QuickCreate => onQuickCreate(),
            _ => otherwise(Value)
        };

    public void Match(Action onManual, Action onQuickCreate, Action<string> otherwise)
    {
        if (this == Manual) onManual();
        else if (this == QuickCreate) onQuickCreate();
        else otherwise(Value);
    }
}
