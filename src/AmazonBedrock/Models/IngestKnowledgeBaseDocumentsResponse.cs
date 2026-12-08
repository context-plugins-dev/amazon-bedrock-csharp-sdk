using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IngestKnowledgeBaseDocumentsResponse
{
    /// <summary>
    /// A list of objects, each of which contains information about the documents that were ingested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentDetails")]
    public IReadOnlyList<KnowledgeBaseDocumentDetail>? DocumentDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IngestKnowledgeBaseDocumentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentDetails.ValueEquals(other.DocumentDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
