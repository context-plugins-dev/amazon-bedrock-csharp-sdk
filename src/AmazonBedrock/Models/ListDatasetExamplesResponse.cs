using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ListDatasetExamplesResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the dataset.
    /// </summary>
    [JsonPropertyName("datasetArn")]
    public required string DatasetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the dataset.
    /// </summary>
    [JsonPropertyName("datasetId")]
    public required string DatasetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version returned.
    /// </summary>
    [JsonPropertyName("datasetVersion")]
    public required string DatasetVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Paginated example content. Each element is a JSON object containing at least an exampleId field plus the schema-specific content fields.
    /// </summary>
    [JsonPropertyName("examples")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Examples
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    /// <summary>
    /// The token for the next page of results, or null if there are no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDatasetExamplesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetArn.ValueEquals(other.DatasetArn)
            && DatasetId.ValueEquals(other.DatasetId)
            && DatasetVersion.ValueEquals(other.DatasetVersion)
            && Examples.ValueEquals(other.Examples)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetArn);
        hash.AddValue(DatasetId);
        hash.AddValue(DatasetVersion);
        hash.AddValue(Examples);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
