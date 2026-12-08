using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetResourcePaymentTokenResponse
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("paymentTokenResponse")]
    public required PaymentTokenResponseOutput PaymentTokenResponse
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
