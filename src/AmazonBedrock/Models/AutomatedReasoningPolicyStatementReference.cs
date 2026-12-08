using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyStatementReference
{
    /// <summary>
    /// The unique identifier of the document containing the referenced statement.
    /// </summary>
    [JsonPropertyName("documentId")]
    public required string DocumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the specific atomic statement being referenced.
    /// </summary>
    [JsonPropertyName("statementId")]
    public required string StatementId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
