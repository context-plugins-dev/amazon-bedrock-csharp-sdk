using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesDeleteConsentPortalRequest
{
    /// <summary>
    /// The identifier of the consent portal. You can specify either the consent portal ID or its Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("consentPortalIdentifier")]
    public required string ConsentPortalIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
