using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KnowledgebasesRequestUpdateKnowledgeBase
{
    /// <summary>
    /// Specifies a new name for the knowledge base.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies a new description for the knowledge base.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies a different Amazon Resource Name (ARN) of the IAM role with permissions to invoke API operations on the knowledge base.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("knowledgeBaseConfiguration")]
    public required KnowledgeBaseConfiguration KnowledgeBaseConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public StorageConfiguration? StorageConfiguration { get; init; }

    /// <summary>
    /// Specifies up to 30 custom metadata field configurations for a managed knowledge base. The list that you specify replaces the existing configurations. The update removes any configuration that you leave out, and its field is no longer searchable. An empty list removes all configurations. If you don't specify a list, the existing configurations don't change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataConfigurations")]
    public IReadOnlyList<MetadataConfiguration>? MetadataConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KnowledgebasesRequestUpdateKnowledgeBase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && RoleArn.ValueEquals(other.RoleArn)
            && KnowledgeBaseConfiguration.ValueEquals(other.KnowledgeBaseConfiguration)
            && StorageConfiguration.ValueEquals(other.StorageConfiguration)
            && MetadataConfigurations.ValueEquals(other.MetadataConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(RoleArn);
        hash.AddValue(KnowledgeBaseConfiguration);
        hash.AddValue(StorageConfiguration);
        hash.AddValue(MetadataConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
