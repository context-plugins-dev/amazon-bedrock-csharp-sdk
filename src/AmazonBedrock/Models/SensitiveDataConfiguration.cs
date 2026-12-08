using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record SensitiveDataConfiguration
{
    /// <summary>
    /// Mode for sensitive data detection
    /// </summary>
    [JsonPropertyName("detectionMode")]
    public required DetectionMode DetectionMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Scope of detection - what types of sensitive data to detect
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectionScope")]
    public IReadOnlyList<DetectionScope>? DetectionScope { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("piiEntitiesConfiguration")]
    public PiiEntitiesConfiguration? PiiEntitiesConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SensitiveDataConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectionMode.ValueEquals(other.DetectionMode)
            && DetectionScope.ValueEquals(other.DetectionScope)
            && PiiEntitiesConfiguration.ValueEquals(other.PiiEntitiesConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectionMode);
        hash.AddValue(DetectionScope);
        hash.AddValue(PiiEntitiesConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
