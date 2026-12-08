using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicySourceDocument
{
    /// <summary>
    /// The raw content of the source document as a binary blob.
    /// </summary>
    [JsonPropertyName("document")]
    public required string Document
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The MIME type of the document (e.g., application/pdf, text/plain).
    /// </summary>
    [JsonPropertyName("documentContentType")]
    public required DocumentContentTypeAmazonBedrockOperationsApi DocumentContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the source document for identification purposes.
    /// </summary>
    [JsonPropertyName("documentName")]
    public required string DocumentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description providing context about the document's content and purpose.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentDescription")]
    public string? DocumentDescription { get; init; }

    /// <summary>
    /// A SHA-256 hash of the document content, used for verification and integrity checking.
    /// </summary>
    [JsonPropertyName("documentHash")]
    public required string DocumentHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
