using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record KnowledgeBase
{
    /// <summary>
    /// The unique identifier of the knowledge base.
    /// </summary>
    [JsonPropertyName("knowledgeBaseId")]
    public required string KnowledgeBaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the knowledge base.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the knowledge base.
    /// </summary>
    [JsonPropertyName("knowledgeBaseArn")]
    public required string KnowledgeBaseArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the knowledge base.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role with permissions to invoke API operations on the knowledge base.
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
    /// The status of the knowledge base. The following statuses are possible: CREATING – The knowledge base is being created. ACTIVE – The knowledge base is ready to be queried. DELETING – The knowledge base is being deleted. UPDATING – The knowledge base is being updated. FAILED – The knowledge base API operation failed.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockKnowledgeBasesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the knowledge base was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time the knowledge base was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// A list of reasons that the API operation on the knowledge base failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// The custom metadata field configurations of the knowledge base. Each configuration specifies whether its field is searchable (ENABLED or DISABLED). If the update fails, the knowledge base status becomes UPDATE_UNSUCCESSFUL, the field configurations revert to their previous values, and failureReasons describes the cause. You can retry the update from UPDATE_UNSUCCESSFUL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataConfigurations")]
    public IReadOnlyList<MetadataConfiguration>? MetadataConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KnowledgeBase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KnowledgeBaseId.ValueEquals(other.KnowledgeBaseId)
            && Name.ValueEquals(other.Name)
            && KnowledgeBaseArn.ValueEquals(other.KnowledgeBaseArn)
            && Description.ValueEquals(other.Description)
            && RoleArn.ValueEquals(other.RoleArn)
            && KnowledgeBaseConfiguration.ValueEquals(other.KnowledgeBaseConfiguration)
            && StorageConfiguration.ValueEquals(other.StorageConfiguration)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && MetadataConfigurations.ValueEquals(other.MetadataConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KnowledgeBaseId);
        hash.AddValue(Name);
        hash.AddValue(KnowledgeBaseArn);
        hash.AddValue(Description);
        hash.AddValue(RoleArn);
        hash.AddValue(KnowledgeBaseConfiguration);
        hash.AddValue(StorageConfiguration);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FailureReasons);
        hash.AddValue(MetadataConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
