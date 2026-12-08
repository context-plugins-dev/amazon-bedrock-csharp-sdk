using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveActionDetails
{
    [JsonPropertyName("inputQuery")]
    public required AgenticRetrieveMessageContent InputQuery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of source retrievers targeted by this action.
    /// </summary>
    [JsonPropertyName("sourceRetrievers")]
    public required IReadOnlyList<AgenticRetrieveSourceRetriever> SourceRetrievers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgenticRetrieveActionDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputQuery.ValueEquals(other.InputQuery)
            && SourceRetrievers.ValueEquals(other.SourceRetrievers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputQuery);
        hash.AddValue(SourceRetrievers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
