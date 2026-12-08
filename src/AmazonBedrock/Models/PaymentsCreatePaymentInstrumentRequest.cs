using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PaymentsCreatePaymentInstrumentRequest
{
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
    /// The ID of the payment connector to use for this instrument.
    /// </summary>
    [JsonPropertyName("paymentConnectorId")]
    public required string PaymentConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of payment instrument being created.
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
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
