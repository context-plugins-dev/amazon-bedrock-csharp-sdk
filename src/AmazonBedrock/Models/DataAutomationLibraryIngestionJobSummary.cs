using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataAutomationLibraryIngestionJobSummary
{
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("jobStatus")]
    public required JobStatusDataAutomationLibraryIngestionJobSummary JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("entityType")]
    public string EntityType { get; } = "VOCABULARY";

    [JsonPropertyName("operationType")]
    public required OperationTypeDataAutomationLibraryIngestionJobSummary OperationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completionTime")]
    public DateTimeOffset? CompletionTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
