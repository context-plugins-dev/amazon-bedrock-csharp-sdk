using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyReportSourceDocument
{
    /// <summary>
    /// The name of the source document that was analyzed.
    /// </summary>
    [JsonPropertyName("documentName")]
    public required string DocumentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A SHA-256 hash of the document content, used for verification and ensuring the document hasn't changed since analysis.
    /// </summary>
    [JsonPropertyName("documentHash")]
    public required string DocumentHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for this document within the fidelity report.
    /// </summary>
    [JsonPropertyName("documentId")]
    public required string DocumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of atomic statements extracted from this document, representing the fundamental units of meaning used for grounding.
    /// </summary>
    [JsonPropertyName("atomicStatements")]
    public required IReadOnlyList<AutomatedReasoningPolicyAtomicStatement> AtomicStatements
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The document's content organized into annotated chunks with line number information for precise referencing.
    /// </summary>
    [JsonPropertyName("documentContent")]
    public required IReadOnlyList<AutomatedReasoningPolicyAnnotatedChunk> DocumentContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyReportSourceDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentName.ValueEquals(other.DocumentName)
            && DocumentHash.ValueEquals(other.DocumentHash)
            && DocumentId.ValueEquals(other.DocumentId)
            && AtomicStatements.ValueEquals(other.AtomicStatements)
            && DocumentContent.ValueEquals(other.DocumentContent)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentName);
        hash.AddValue(DocumentHash);
        hash.AddValue(DocumentId);
        hash.AddValue(AtomicStatements);
        hash.AddValue(DocumentContent);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
