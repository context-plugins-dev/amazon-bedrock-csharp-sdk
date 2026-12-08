using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record UserIntentClusteringResultContent
{
    /// <summary>
    /// The list of user intent clusters identified across analyzed sessions.
    /// </summary>
    [JsonPropertyName("userIntents")]
    public required IReadOnlyList<UserIntentCluster> UserIntents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserIntentClusteringResultContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserIntents.ValueEquals(other.UserIntents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserIntents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
