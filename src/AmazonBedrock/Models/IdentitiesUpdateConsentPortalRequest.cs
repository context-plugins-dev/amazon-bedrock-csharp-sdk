using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesUpdateConsentPortalRequest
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

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that the consent portal assumes to access the resources defined in its sources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idpConfig")]
    public ConsentPortalIdpConfig? IdpConfig { get; init; }

    /// <summary>
    /// The description of the consent portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
