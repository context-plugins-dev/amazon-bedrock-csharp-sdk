using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IngestionJobStatistics
{
    /// <summary>
    /// The total number of source documents that were scanned. Includes new, updated, and unchanged documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfDocumentsScanned")]
    public string? NumberOfDocumentsScanned { get; init; }

    /// <summary>
    /// The total number of metadata files that were scanned. Includes new, updated, and unchanged files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfMetadataDocumentsScanned")]
    public string? NumberOfMetadataDocumentsScanned { get; init; }

    /// <summary>
    /// The number of new source documents in the data source that were successfully indexed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfNewDocumentsIndexed")]
    public string? NumberOfNewDocumentsIndexed { get; init; }

    /// <summary>
    /// The number of modified source documents in the data source that were successfully indexed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfModifiedDocumentsIndexed")]
    public string? NumberOfModifiedDocumentsIndexed { get; init; }

    /// <summary>
    /// The number of metadata files that were updated or deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfMetadataDocumentsModified")]
    public string? NumberOfMetadataDocumentsModified { get; init; }

    /// <summary>
    /// The number of source documents that were deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfDocumentsDeleted")]
    public string? NumberOfDocumentsDeleted { get; init; }

    /// <summary>
    /// The number of source documents that failed to be ingested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfDocumentsFailed")]
    public string? NumberOfDocumentsFailed { get; init; }

    /// <summary>
    /// The number of source documents that were skipped during ingestion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfDocumentsSkipped")]
    public string? NumberOfDocumentsSkipped { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
