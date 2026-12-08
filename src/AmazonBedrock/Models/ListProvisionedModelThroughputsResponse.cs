using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ListProvisionedModelThroughputsResponse
{
    /// <summary>
    /// If there are more results than the number you specified in the maxResults field, this value is returned. To see the next batch of results, include this value in the nextToken field in another list request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of summaries, one for each Provisioned Throughput in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisionedModelSummaries")]
    public IReadOnlyList<ProvisionedModelSummary>? ProvisionedModelSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListProvisionedModelThroughputsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && ProvisionedModelSummaries.ValueEquals(other.ProvisionedModelSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(ProvisionedModelSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
