using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AddDatasetExamplesResponse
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
    /// The current status of the dataset.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantMfzfgp Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of examples added.
    /// </summary>
    [JsonPropertyName("addedCount")]
    public required int AddedCount { get; init; }

    /// <summary>
    /// The timestamp when the examples were added.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// IDs of all added examples (auto-generated UUIDs).
    /// </summary>
    [JsonPropertyName("exampleIds")]
    public required IReadOnlyList<string> ExampleIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddDatasetExamplesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetArn.ValueEquals(other.DatasetArn)
            && DatasetId.ValueEquals(other.DatasetId)
            && Status.ValueEquals(other.Status)
            && AddedCount.ValueEquals(other.AddedCount)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ExampleIds.ValueEquals(other.ExampleIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetArn);
        hash.AddValue(DatasetId);
        hash.AddValue(Status);
        hash.AddValue(AddedCount);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ExampleIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
