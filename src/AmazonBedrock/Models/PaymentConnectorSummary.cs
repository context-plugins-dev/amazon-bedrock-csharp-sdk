using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PaymentConnectorSummary
{
    /// <summary>
    /// The unique identifier of the payment connector.
    /// </summary>
    [JsonPropertyName("paymentConnectorId")]
    public required string PaymentConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the payment connector.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the payment connector, which determines the payment provider integration.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypePaymentConnectorSummary Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies how the payment connector was provisioned. Payment connectors that were created before this field was available return MANUAL. MANUAL - You provided the credential provider configurations, so you own the credentials. QUICK_CREATE - AgentCore provisioned the credential provider for you, so the credentials are service-managed and you can rotate them with RotatePaymentConnectorCredentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisionMode")]
    public ProvisionModeAmazonBedrockOperationsApi? ProvisionMode { get; init; }

    /// <summary>
    /// The current status of the payment connector. Possible values include CREATING, READY, UPDATING, DELETING, CREATE_FAILED, UPDATE_FAILED, and DELETE_FAILED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusPaymentConnectorSummary Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the payment connector was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
