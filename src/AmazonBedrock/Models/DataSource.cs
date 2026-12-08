using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataSource
{
    /// <summary>
    /// The unique identifier of the knowledge base to which the data source belongs.
    /// </summary>
    [JsonPropertyName("knowledgeBaseId")]
    public required string KnowledgeBaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the data source.
    /// </summary>
    [JsonPropertyName("dataSourceId")]
    public required string DataSourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the data source.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the data source. The following statuses are possible: Available – The data source has been created and is ready for ingestion into the knowledge base. Deleting – The data source is being deleted.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockDataSourcesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("dataSourceConfiguration")]
    public required DataSourceConfiguration DataSourceConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverSideEncryptionConfiguration")]
    public ServerSideEncryptionConfiguration? ServerSideEncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vectorIngestionConfiguration")]
    public VectorIngestionConfiguration? VectorIngestionConfiguration { get; init; }

    /// <summary>
    /// The data deletion policy for the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataDeletionPolicy")]
    public DataDeletionPolicy? DataDeletionPolicy { get; init; }

    /// <summary>
    /// The time at which the data source was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the data source was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The detailed reasons on the failure to delete a data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KnowledgeBaseId.ValueEquals(other.KnowledgeBaseId)
            && DataSourceId.ValueEquals(other.DataSourceId)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && DataSourceConfiguration.ValueEquals(other.DataSourceConfiguration)
            && ServerSideEncryptionConfiguration.ValueEquals(other.ServerSideEncryptionConfiguration)
            && VectorIngestionConfiguration.ValueEquals(other.VectorIngestionConfiguration)
            && DataDeletionPolicy.ValueEquals(other.DataDeletionPolicy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KnowledgeBaseId);
        hash.AddValue(DataSourceId);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(DataSourceConfiguration);
        hash.AddValue(ServerSideEncryptionConfiguration);
        hash.AddValue(VectorIngestionConfiguration);
        hash.AddValue(DataDeletionPolicy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FailureReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
