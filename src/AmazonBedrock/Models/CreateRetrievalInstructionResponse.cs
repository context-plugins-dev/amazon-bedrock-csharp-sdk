using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateRetrievalInstructionResponse
{
    /// <summary>
    /// The identifier of the newly created retrieval instruction.
    /// </summary>
    [JsonPropertyName("retrievalInstructionId")]
    public required string RetrievalInstructionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the newly created retrieval instruction.
    /// </summary>
    [JsonPropertyName("retrievalInstructionArn")]
    public required string RetrievalInstructionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the retrieval instruction.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always INACTIVE on this response. The content review has not run when this call returns, so the resource is not yet usable.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockRetrievalinstructionsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always CREATING on this response. Poll GetRetrievalInstruction until this member is neither CREATING nor UPDATING, then read the outcome from it.
    /// </summary>
    [JsonPropertyName("lastTransitionStatus")]
    public required LastTransitionStatus LastTransitionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When you created the retrieval instruction.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the retrieval instruction was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
