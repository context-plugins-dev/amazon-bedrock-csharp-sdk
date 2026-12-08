using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgenticRetrieveCitation
{
    /// <summary>
    /// Character offset start in the answer text.
    /// </summary>
    [JsonPropertyName("startIndex")]
    public required int StartIndex { get; init; }

    /// <summary>
    /// Character offset end (exclusive) in the answer text.
    /// </summary>
    [JsonPropertyName("endIndex")]
    public required int EndIndex { get; init; }

    /// <summary>
    /// References to results that support this span.
    /// </summary>
    [JsonPropertyName("references")]
    public required IReadOnlyList<AgenticRetrieveCitationReference> References
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgenticRetrieveCitation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartIndex.ValueEquals(other.StartIndex)
            && EndIndex.ValueEquals(other.EndIndex)
            && References.ValueEquals(other.References)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartIndex);
        hash.AddValue(EndIndex);
        hash.AddValue(References);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
