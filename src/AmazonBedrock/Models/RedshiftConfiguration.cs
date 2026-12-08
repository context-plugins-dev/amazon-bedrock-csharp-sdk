using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RedshiftConfiguration
{
    /// <summary>
    /// Specifies configurations for Amazon Redshift database storage.
    /// </summary>
    [JsonPropertyName("storageConfigurations")]
    public required IReadOnlyList<RedshiftQueryEngineStorageConfiguration> StorageConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("queryEngineConfiguration")]
    public required RedshiftQueryEngineConfiguration QueryEngineConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryGenerationConfiguration")]
    public QueryGenerationConfiguration? QueryGenerationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RedshiftConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageConfigurations.ValueEquals(other.StorageConfigurations)
            && QueryEngineConfiguration.ValueEquals(other.QueryEngineConfiguration)
            && QueryGenerationConfiguration.ValueEquals(other.QueryGenerationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageConfigurations);
        hash.AddValue(QueryEngineConfiguration);
        hash.AddValue(QueryGenerationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
