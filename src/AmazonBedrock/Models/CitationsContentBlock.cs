using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CitationsContentBlock
{
    /// <summary>
    /// The generated content that is supported by the associated citations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public IReadOnlyList<CitationGeneratedContent>? Content { get; init; }

    /// <summary>
    /// An array of citations that reference the source documents used to generate the associated content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citations")]
    public IReadOnlyList<Citation>? Citations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CitationsContentBlock? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Content.ValueEquals(other.Content)
            && Citations.ValueEquals(other.Citations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Content);
        hash.AddValue(Citations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
