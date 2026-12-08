using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeletePaymentSessionResponse
{
    /// <summary>
    /// The status of the deletion. Always DELETED for successful hard delete.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeletePaymentSessionResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
