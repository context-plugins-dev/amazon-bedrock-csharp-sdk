using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record StripePrivyTokenRequestInput
{
    /// <summary>
    /// The host for the Privy API request. Defaults to "api.privy.io".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestHost")]
    public string? RequestHost { get; init; }

    /// <summary>
    /// The path of the Stripe Privy API request.
    /// </summary>
    [JsonPropertyName("requestPath")]
    public required string RequestPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request body JSON for the Privy API call.
    /// </summary>
    [JsonPropertyName("requestBody")]
    public required string RequestBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Set to true to generate privy-authorization-signature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeAuthorizationSignature")]
    public bool? IncludeAuthorizationSignature { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
