using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveResultItem
{
    [JsonPropertyName("content")]
    public required RetrievalContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Metadata associated with the retrieved item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("sourceRetriever")]
    public required AgenticRetrieveSourceRetriever SourceRetriever
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgenticRetrieveResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Content.ValueEquals(other.Content)
            && Metadata.ValueEquals(other.Metadata)
            && SourceRetriever.ValueEquals(other.SourceRetriever)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Content);
        hash.AddValue(Metadata);
        hash.AddValue(SourceRetriever);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
