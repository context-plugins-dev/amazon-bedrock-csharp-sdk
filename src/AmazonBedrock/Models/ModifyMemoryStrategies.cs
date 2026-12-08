using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModifyMemoryStrategies
{
    /// <summary>
    /// The list of memory strategies to add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addMemoryStrategies")]
    public IReadOnlyList<MemoryStrategyInput>? AddMemoryStrategies { get; init; }

    /// <summary>
    /// The list of memory strategies to modify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifyMemoryStrategies")]
    public IReadOnlyList<ModifyMemoryStrategyInput>? ModifyMemoryStrategiesValue { get; init; }

    /// <summary>
    /// The list of memory strategies to delete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteMemoryStrategies")]
    public IReadOnlyList<DeleteMemoryStrategyInput>? DeleteMemoryStrategies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyMemoryStrategies? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddMemoryStrategies.ValueEquals(other.AddMemoryStrategies)
            && ModifyMemoryStrategiesValue.ValueEquals(other.ModifyMemoryStrategiesValue)
            && DeleteMemoryStrategies.ValueEquals(other.DeleteMemoryStrategies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddMemoryStrategies);
        hash.AddValue(ModifyMemoryStrategiesValue);
        hash.AddValue(DeleteMemoryStrategies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
