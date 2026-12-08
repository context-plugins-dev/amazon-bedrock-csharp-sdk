using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteCapacityProviderOutput
{
    /// <summary>
    /// The unique identifier of the deleted capacity provider.
    /// </summary>
    [JsonPropertyName("capacityProviderId")]
    public required string CapacityProviderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the capacity provider. For possible values, see CapacityProviderStatus.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockCapacityProvidersApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
