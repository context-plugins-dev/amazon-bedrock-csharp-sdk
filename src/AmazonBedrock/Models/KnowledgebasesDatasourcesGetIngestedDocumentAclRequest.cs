using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KnowledgebasesDatasourcesGetIngestedDocumentAclRequest
{
    /// <summary>
    /// The unique identifier of the document to retrieve the ingested access control list (ACL) for.
    /// </summary>
    [JsonPropertyName("documentId")]
    public required string DocumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
