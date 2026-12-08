using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PaymentsCreatePaymentSessionRequest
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limits")]
    public SessionLimits? Limits { get; init; }

    /// <summary>
    /// The session expiry time in minutes. Must be between 15 and 480 minutes.
    /// </summary>
    [JsonPropertyName("expiryTimeInMinutes")]
    public required int ExpiryTimeInMinutes { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
