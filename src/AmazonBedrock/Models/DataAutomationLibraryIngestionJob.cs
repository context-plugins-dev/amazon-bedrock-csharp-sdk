using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataAutomationLibraryIngestionJob
{
    /// <summary>
    /// ARN of the DataAutomationLibraryIngestionJob
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp when the DataAutomationLibraryIngestionJob was created
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The entity type associated with DataAutomationLibraryIngestionJob
    /// </summary>
    [JsonPropertyName("entityType")]
    public string EntityType { get; } = "VOCABULARY";

    /// <summary>
    /// The operation associated with DataAutomationLibraryIngestionJob
    /// </summary>
    [JsonPropertyName("operationType")]
    public required OperationType OperationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the DataAutomationLibraryIngestionJob
    /// </summary>
    [JsonPropertyName("jobStatus")]
    public required JobStatusAmazonBedrockLibraryIngestionJobsApi JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputConfiguration")]
    public required OutputConfiguration OutputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp when the DataAutomationLibraryIngestionJob was completed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completionTime")]
    public DateTimeOffset? CompletionTime { get; init; }

    /// <summary>
    /// Error message
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Error type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorType")]
    public string? ErrorType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
