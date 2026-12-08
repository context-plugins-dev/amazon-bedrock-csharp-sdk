using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PaymentsGetPaymentSessionRequest
{
    /// <summary>
    /// The ARN of the payment manager that owns this session.
    /// </summary>
    [JsonPropertyName("paymentManagerArn")]
    public required string PaymentManagerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the payment session to retrieve.
    /// </summary>
    [JsonPropertyName("paymentSessionId")]
    public required string PaymentSessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
