using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PaymentsGetPaymentInstrumentBalanceRequest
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
    /// The ID of the payment connector associated with this instrument.
    /// </summary>
    [JsonPropertyName("paymentConnectorId")]
    public required string PaymentConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the payment instrument to query balance for.
    /// </summary>
    [JsonPropertyName("paymentInstrumentId")]
    public required string PaymentInstrumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specific blockchain chain to query balance on. Required because balances are chain-specific.
    /// </summary>
    [JsonPropertyName("chain")]
    public required ChainPaymentsGetPaymentInstrumentBalanceRequest Chain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token to query balance for. Only tokens supported for X402 payments are returned.
    /// </summary>
    [JsonPropertyName("token")]
    public string Token { get; } = "USDC";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
