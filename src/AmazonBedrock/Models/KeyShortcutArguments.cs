using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KeyShortcutArguments
{
    /// <summary>
    /// The key combination to press (for example, ["ctrl", "s"]). Maximum 5 keys.
    /// </summary>
    [JsonPropertyName("keys")]
    public required IReadOnlyList<string> Keys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KeyShortcutArguments? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Keys.ValueEquals(other.Keys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Keys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
