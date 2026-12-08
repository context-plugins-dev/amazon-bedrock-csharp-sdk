using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PaymentsGetPaymentInstrumentRequest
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
    /// The ID of the payment connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentConnectorId")]
    public string? PaymentConnectorId { get; init; }

    /// <summary>
    /// The ID of the payment instrument to retrieve.
    /// </summary>
    [JsonPropertyName("paymentInstrumentId")]
    public required string PaymentInstrumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
