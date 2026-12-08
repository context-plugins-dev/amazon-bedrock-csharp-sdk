using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeletePaymentInstrumentResponse
{
    /// <summary>
    /// The status of the instrument after deletion. Always DELETED for successful soft delete.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeletePaymentInstrumentResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
