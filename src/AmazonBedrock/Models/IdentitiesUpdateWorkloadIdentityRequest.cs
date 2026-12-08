using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesUpdateWorkloadIdentityRequest
{
    /// <summary>
    /// The name of the workload identity to update.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new list of allowed OAuth2 return URLs for resources associated with this workload identity. This list replaces the existing list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResourceOauth2ReturnUrls")]
    public IReadOnlyList<string>? AllowedResourceOauth2ReturnUrls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdentitiesUpdateWorkloadIdentityRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && AllowedResourceOauth2ReturnUrls.ValueEquals(other.AllowedResourceOauth2ReturnUrls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(AllowedResourceOauth2ReturnUrls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
