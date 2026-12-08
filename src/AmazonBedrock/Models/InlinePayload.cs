using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record InlinePayload
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upsertEntitiesInfo")]
    public IReadOnlyList<UpsertEntityInfo>? UpsertEntitiesInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteEntitiesInfo")]
    public DeleteEntitiesInfo? DeleteEntitiesInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlinePayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UpsertEntitiesInfo.ValueEquals(other.UpsertEntitiesInfo)
            && DeleteEntitiesInfo.ValueEquals(other.DeleteEntitiesInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UpsertEntitiesInfo);
        hash.AddValue(DeleteEntitiesInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
