using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateCapacityProviderOutput
{
    /// <summary>
    /// The unique identifier of the created capacity provider.
    /// </summary>
    [JsonPropertyName("capacityProviderId")]
    public required string CapacityProviderId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the capacity provider.
    /// </summary>
    [JsonPropertyName("capacityProviderArn")]
    public required string CapacityProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the capacity provider.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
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
