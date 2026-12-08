using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GuardrailConverseTextBlock
{
    /// <summary>
    /// The text that you want to guard.
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The qualifier details for the guardrails contextual grounding filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("qualifiers")]
    public IReadOnlyList<Qualifier>? Qualifiers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailConverseTextBlock? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Qualifiers.ValueEquals(other.Qualifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Qualifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
