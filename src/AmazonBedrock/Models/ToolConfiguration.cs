using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ToolConfiguration
{
    /// <summary>
    /// An array of tools that you want to pass to a model.
    /// </summary>
    [JsonPropertyName("tools")]
    public required IReadOnlyList<Tool> Tools
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolChoice")]
    public ToolChoice? ToolChoice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ToolConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tools.ValueEquals(other.Tools)
            && ToolChoice.ValueEquals(other.ToolChoice)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tools);
        hash.AddValue(ToolChoice);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
