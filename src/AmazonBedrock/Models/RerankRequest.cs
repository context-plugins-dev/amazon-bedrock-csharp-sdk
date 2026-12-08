using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RerankRequest
{
    /// <summary>
    /// An array of objects, each of which contains information about a query to submit to the reranker model.
    /// </summary>
    [JsonPropertyName("queries")]
    public required IReadOnlyList<RerankQuery> Queries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of objects, each of which contains information about the sources to rerank.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<RerankSource> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("rerankingConfiguration")]
    public required RerankingConfiguration RerankingConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If the total number of results was greater than could fit in a response, a token is returned in the nextToken field. You can enter that token in this field to return the next batch of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RerankRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Queries.ValueEquals(other.Queries)
            && Sources.ValueEquals(other.Sources)
            && RerankingConfiguration.ValueEquals(other.RerankingConfiguration)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Queries);
        hash.AddValue(Sources);
        hash.AddValue(RerankingConfiguration);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
