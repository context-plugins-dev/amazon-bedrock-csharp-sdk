using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MppPaymentOutput
{
    /// <summary>
    /// The MPP protocol version, for example "1" or "2".
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The id of the challenge that was paid, echoed from the input challenge so you can correlate the result without decoding the credential.
    /// </summary>
    [JsonPropertyName("selectedPaymentId")]
    public required string SelectedPaymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Ready-to-send value for the Authorization header, in the form "Payment &amp;lt;base64url-token&amp;gt;". Attach this header and retry the original request. To inspect the full credential, base64url-decode the token.
    /// </summary>
    [JsonPropertyName("paymentCredential")]
    public required string PaymentCredential
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
