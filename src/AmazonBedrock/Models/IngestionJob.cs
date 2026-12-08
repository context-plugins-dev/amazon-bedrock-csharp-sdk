using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record IngestionJob
{
    /// <summary>
    /// The unique identifier of the knowledge for the data ingestion job.
    /// </summary>
    [JsonPropertyName("knowledgeBaseId")]
    public required string KnowledgeBaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the data source for the data ingestion job.
    /// </summary>
    [JsonPropertyName("dataSourceId")]
    public required string DataSourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the data ingestion job.
    /// </summary>
    [JsonPropertyName("ingestionJobId")]
    public required string IngestionJobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the data ingestion job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The status of the data ingestion job.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockIngestionjobsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statistics")]
    public IngestionJobStatistics? Statistics { get; init; }

    /// <summary>
    /// A list of reasons that the data ingestion job failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// The time the data ingestion job started. If you stop a data ingestion job, the startedAt time is the time the job was started before the job was stopped.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required DateTimeOffset StartedAt { get; init; }

    /// <summary>
    /// The time the data ingestion job was last updated. If you stop a data ingestion job, the updatedAt time is the time the job was stopped.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The time at which all text content in the data ingestion job finished extraction and became available to query. This time isn't returned until text extraction is complete for all the documents in the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textReadyAt")]
    public DateTimeOffset? TextReadyAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IngestionJob? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KnowledgeBaseId.ValueEquals(other.KnowledgeBaseId)
            && DataSourceId.ValueEquals(other.DataSourceId)
            && IngestionJobId.ValueEquals(other.IngestionJobId)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && Statistics.ValueEquals(other.Statistics)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && StartedAt.ValueEquals(other.StartedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && TextReadyAt.ValueEquals(other.TextReadyAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KnowledgeBaseId);
        hash.AddValue(DataSourceId);
        hash.AddValue(IngestionJobId);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(Statistics);
        hash.AddValue(FailureReasons);
        hash.AddValue(StartedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(TextReadyAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
