using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RerankDocument
{
    /// <summary>
    /// The type of document to rerank.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeRerankDocument Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textDocument")]
    public RerankTextDocument? TextDocument { get; init; }

    /// <summary>
    /// Contains a JSON document to rerank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jsonDocument")]
    public IReadOnlyDictionary<string, JsonElement>? JsonDocument
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RerankDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && TextDocument.ValueEquals(other.TextDocument)
            && JsonDocument.ValueEquals(other.JsonDocument)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(TextDocument);
        hash.AddValue(JsonDocument);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
