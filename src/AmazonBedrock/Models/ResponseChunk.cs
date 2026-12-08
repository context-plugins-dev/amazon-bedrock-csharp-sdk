using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ResponseChunk
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentStart")]
    public IReadOnlyDictionary<string, JsonElement>? ContentStart
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentDelta")]
    public ContentDeltaEvent? ContentDelta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentStop")]
    public ContentStopEvent? ContentStop { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResponseChunk? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContentStart.ValueEquals(other.ContentStart)
            && ContentDelta.ValueEquals(other.ContentDelta)
            && ContentStop.ValueEquals(other.ContentStop)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContentStart);
        hash.AddValue(ContentDelta);
        hash.AddValue(ContentStop);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
