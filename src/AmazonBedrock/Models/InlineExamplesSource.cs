using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InlineExamplesSource
{
    /// <summary>
    /// Examples to add. Each example is assigned an auto-generated UUID.
    /// </summary>
    [JsonPropertyName("examples")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Examples
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlineExamplesSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Examples.ValueEquals(other.Examples)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Examples);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
