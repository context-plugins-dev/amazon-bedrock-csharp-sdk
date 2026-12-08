using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UpdateWorkloadIdentityResponse
{
    /// <summary>
    /// The name of the workload identity.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the workload identity.
    /// </summary>
    [JsonPropertyName("workloadIdentityArn")]
    public required string WorkloadIdentityArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of allowed OAuth2 return URLs for resources associated with this workload identity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResourceOauth2ReturnUrls")]
    public IReadOnlyList<string>? AllowedResourceOauth2ReturnUrls { get; init; }

    /// <summary>
    /// The timestamp when the workload identity was created.
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required string CreatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the workload identity was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedTime")]
    public required string LastUpdatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateWorkloadIdentityResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && WorkloadIdentityArn.ValueEquals(other.WorkloadIdentityArn)
            && AllowedResourceOauth2ReturnUrls.ValueEquals(other.AllowedResourceOauth2ReturnUrls)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(WorkloadIdentityArn);
        hash.AddValue(AllowedResourceOauth2ReturnUrls);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
