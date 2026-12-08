using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The provision mode for creating the payment connector. If you don't specify a value, the default is MANUAL. MANUAL - You provide the credential provider configurations directly. QUICK_CREATE - The service orchestrates OAuth consent and provisions the credential provider for you.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProvisionModePaymentsManagersConnectorsRequest>))]
public sealed class ProvisionModePaymentsManagersConnectorsRequest : OpenStringEnum<ProvisionModePaymentsManagersConnectorsRequest>
{
    private ProvisionModePaymentsManagersConnectorsRequest(string value) : base(value)
    {
    }

    public static readonly ProvisionModePaymentsManagersConnectorsRequest Manual = new("MANUAL");

    public static readonly ProvisionModePaymentsManagersConnectorsRequest QuickCreate = new("QUICK_CREATE");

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
