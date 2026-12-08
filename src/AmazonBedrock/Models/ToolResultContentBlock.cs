using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ToolResultContentBlock
{
    /// <summary>
    /// A tool result that is JSON format data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("json")]
    public IReadOnlyDictionary<string, JsonElement>? Json
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A tool result that is text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    public ImageBlock? Image { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document")]
    public DocumentBlock? Document { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("video")]
    public VideoBlock? Video { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchResult")]
    public SearchResultBlock? SearchResult { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ToolResultContentBlock? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Json.ValueEquals(other.Json)
            && Text.ValueEquals(other.Text)
            && Image.ValueEquals(other.Image)
            && Document.ValueEquals(other.Document)
            && Video.ValueEquals(other.Video)
            && SearchResult.ValueEquals(other.SearchResult)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Json);
        hash.AddValue(Text);
        hash.AddValue(Image);
        hash.AddValue(Document);
        hash.AddValue(Video);
        hash.AddValue(SearchResult);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
