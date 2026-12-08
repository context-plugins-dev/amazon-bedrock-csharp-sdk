using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RetrievalResultContent
{
    /// <summary>
    /// The type of content in the retrieval result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeRetrievalResultContent? Type { get; init; }

    /// <summary>
    /// The cited text from the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    /// A data URI with base64-encoded content from the data source. The URI is in the following format: returned in the following format: data:image/jpeg;base64,${base64-encoded string}.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("byteContent")]
    public string? ByteContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("video")]
    public VideoSegment? Video { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audio")]
    public AudioSegment? Audio { get; init; }

    /// <summary>
    /// Specifies information about the rows with the cells to return in retrieval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("row")]
    public IReadOnlyList<RetrievalResultContentColumn>? Row { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RetrievalResultContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Text.ValueEquals(other.Text)
            && ByteContent.ValueEquals(other.ByteContent)
            && Video.ValueEquals(other.Video)
            && Audio.ValueEquals(other.Audio)
            && Row.ValueEquals(other.Row)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Text);
        hash.AddValue(ByteContent);
        hash.AddValue(Video);
        hash.AddValue(Audio);
        hash.AddValue(Row);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
