using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetFoundationModelAvailabilityResponse
{
    /// <summary>
    /// The model Id of the foundation model.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("agreementAvailability")]
    public required AgreementAvailability AgreementAvailability
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Authorization status.
    /// </summary>
    [JsonPropertyName("authorizationStatus")]
    public required AuthorizationStatus AuthorizationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Entitlement availability.
    /// </summary>
    [JsonPropertyName("entitlementAvailability")]
    public required EntitlementAvailability EntitlementAvailability
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Region availability.
    /// </summary>
    [JsonPropertyName("regionAvailability")]
    public required RegionAvailability RegionAvailability
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
