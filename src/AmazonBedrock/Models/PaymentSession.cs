using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PaymentSession
{
    /// <summary>
    /// The unique identifier of the payment session.
    /// </summary>
    [JsonPropertyName("paymentSessionId")]
    public required string PaymentSessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The user ID associated with this session.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The session expiry time in minutes.
    /// </summary>
    [JsonPropertyName("expiryTimeInMinutes")]
    public required int ExpiryTimeInMinutes { get; init; }

    /// <summary>
    /// The timestamp when the session was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableLimits")]
    public AvailableLimits? AvailableLimits { get; init; }

    /// <summary>
    /// The timestamp when the session was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
