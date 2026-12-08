using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KnowledgeBaseRetrievalResult
{
    [JsonPropertyName("content")]
    public required RetrievalResultContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public RetrievalResultLocation? Location { get; init; }

    /// <summary>
    /// The level of relevance of the result to the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score")]
    public double? Score { get; init; }

    /// <summary>
    /// Contains metadata attributes and their values for the file in the data source. For more information, see Metadata and filtering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The unique identifier of the document. Use with GetDocumentContent to retrieve the full document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentId")]
    public string? DocumentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KnowledgeBaseRetrievalResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Content.ValueEquals(other.Content)
            && Location.ValueEquals(other.Location)
            && Score.ValueEquals(other.Score)
            && Metadata.ValueEquals(other.Metadata)
            && DocumentId.ValueEquals(other.DocumentId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Content);
        hash.AddValue(Location);
        hash.AddValue(Score);
        hash.AddValue(Metadata);
        hash.AddValue(DocumentId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
