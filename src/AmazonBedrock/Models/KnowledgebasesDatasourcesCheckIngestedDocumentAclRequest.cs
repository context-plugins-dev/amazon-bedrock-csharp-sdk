using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KnowledgebasesDatasourcesCheckIngestedDocumentAclRequest
{
    /// <summary>
    /// The unique identifier of the document to check access for.
    /// </summary>
    [JsonPropertyName("documentId")]
    public required string DocumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("userContext")]
    public required UserContext UserContext
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
