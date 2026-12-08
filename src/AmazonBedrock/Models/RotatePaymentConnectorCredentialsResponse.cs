using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RotatePaymentConnectorCredentialsResponse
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
    /// The unique identifier of the parent payment manager.
    /// </summary>
    [JsonPropertyName("paymentManagerId")]
    public required string PaymentManagerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the payment connector was last updated, which is when the rotation completed.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    /// <summary>
    /// The current status of the payment connector, which is READY after a successful rotation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusRotatePaymentConnectorCredentialsResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
