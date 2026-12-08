using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PaymentInstrument
{
    /// <summary>
    /// The unique identifier for this payment instrument.
    /// </summary>
    [JsonPropertyName("paymentInstrumentId")]
    public required string PaymentInstrumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the payment manager that owns this payment instrument.
    /// </summary>
    [JsonPropertyName("paymentManagerArn")]
    public required string PaymentManagerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the payment connector associated with this instrument.
    /// </summary>
    [JsonPropertyName("paymentConnectorId")]
    public required string PaymentConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user ID associated with this payment instrument.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of payment instrument (e.g., EMBEDDED_CRYPTO_WALLET).
    /// </summary>
    [JsonPropertyName("paymentInstrumentType")]
    public string PaymentInstrumentType { get; } = "EMBEDDED_CRYPTO_WALLET";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("paymentInstrumentDetails")]
    public required PaymentInstrumentDetails PaymentInstrumentDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when this payment instrument was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The current status of this payment instrument.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockPaymentsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when this payment instrument was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
