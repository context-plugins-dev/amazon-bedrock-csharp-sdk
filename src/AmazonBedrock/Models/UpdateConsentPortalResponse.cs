using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdateConsentPortalResponse
{
    /// <summary>
    /// The resources served by the consent portal.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<ConsentPortalSource> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the consent portal.
    /// </summary>
    [JsonPropertyName("consentPortalArn")]
    public required string ConsentPortalArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the consent portal.
    /// </summary>
    [JsonPropertyName("consentPortalId")]
    public required string ConsentPortalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp for when the consent portal was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the consent portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that the consent portal assumes to access the resources defined in its sources.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("idpConfig")]
    public required ConsentPortalIdpConfig IdpConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the consent portal.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL used to access the consent portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portalUrl")]
    public string? PortalUrl { get; init; }

    /// <summary>
    /// The current status of the consent portal.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockIdentitiesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A message that provides additional information about the current status of the consent portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The timestamp for when the consent portal was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateConsentPortalResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sources.ValueEquals(other.Sources)
            && ConsentPortalArn.ValueEquals(other.ConsentPortalArn)
            && ConsentPortalId.ValueEquals(other.ConsentPortalId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Description.ValueEquals(other.Description)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && IdpConfig.ValueEquals(other.IdpConfig)
            && Name.ValueEquals(other.Name)
            && PortalUrl.ValueEquals(other.PortalUrl)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sources);
        hash.AddValue(ConsentPortalArn);
        hash.AddValue(ConsentPortalId);
        hash.AddValue(CreatedAt);
        hash.AddValue(Description);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(IdpConfig);
        hash.AddValue(Name);
        hash.AddValue(PortalUrl);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
