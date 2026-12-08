using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DeleteRetrievalInstructionResponse
{
    /// <summary>
    /// The identifier of the deleted retrieval instruction.
    /// </summary>
    [JsonPropertyName("retrievalInstructionId")]
    public required string RetrievalInstructionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the retrieval instruction.
    /// </summary>
    [JsonPropertyName("retrievalInstructionArn")]
    public required string RetrievalInstructionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version that you deleted. Absent when you deleted the whole retrieval instruction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
