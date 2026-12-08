using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyBuildWorkflowDocument
{
    /// <summary>
    /// The actual content of the source document that will be analyzed to extract policy rules and concepts.
    /// </summary>
    [JsonPropertyName("document")]
    public required string Document
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The MIME type of the document content (e.g., text/plain, application/pdf, text/markdown).
    /// </summary>
    [JsonPropertyName("documentContentType")]
    public required DocumentContentTypeAutomatedReasoningPolicyBuildWorkflowDocument DocumentContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A descriptive name for the document that helps identify its purpose and content.
    /// </summary>
    [JsonPropertyName("documentName")]
    public required string DocumentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A detailed description of the document's content and how it should be used in the policy generation process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentDescription")]
    public string? DocumentDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
