using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MemoryRecordOutput
{
    /// <summary>
    /// The unique ID associated to the memory record.
    /// </summary>
    [JsonPropertyName("memoryRecordId")]
    public required string MemoryRecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the memory record operation (e.g., SUCCEEDED, FAILED).
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockMemoryrecordsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client-provided identifier that was used to track this record operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestIdentifier")]
    public string? RequestIdentifier { get; init; }

    /// <summary>
    /// The error code returned when the memory record operation fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorCode")]
    public int? ErrorCode { get; init; }

    /// <summary>
    /// A human-readable error message describing why the memory record operation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
