using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ManagedKnowledgeBaseConnectorConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletionProtectionConfiguration")]
    public DeletionProtectionConfiguration? DeletionProtectionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mediaExtractionConfiguration")]
    public MediaExtractionConfiguration? MediaExtractionConfiguration { get; init; }

    /// <summary>
    /// Connector-specific parameters. For more information, see Connect a data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorParameters")]
    public IReadOnlyDictionary<string, JsonElement>? ConnectorParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncSchedule")]
    public SyncSchedule? SyncSchedule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedKnowledgeBaseConnectorConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeletionProtectionConfiguration.ValueEquals(other.DeletionProtectionConfiguration)
            && MediaExtractionConfiguration.ValueEquals(other.MediaExtractionConfiguration)
            && ConnectorParameters.ValueEquals(other.ConnectorParameters)
            && SyncSchedule.ValueEquals(other.SyncSchedule)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeletionProtectionConfiguration);
        hash.AddValue(MediaExtractionConfiguration);
        hash.AddValue(ConnectorParameters);
        hash.AddValue(SyncSchedule);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
