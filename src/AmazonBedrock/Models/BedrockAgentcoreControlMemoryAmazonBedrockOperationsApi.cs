using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentcoreControlMemoryAmazonBedrockOperationsApi
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the memory.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the memory.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the memory.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the KMS key used to encrypt the memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// The ARN of the IAM role that provides permissions for the memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryExecutionRoleArn")]
    public string? MemoryExecutionRoleArn { get; init; }

    /// <summary>
    /// The number of days after which memory events will expire.
    /// </summary>
    [JsonPropertyName("eventExpiryDuration")]
    public required int EventExpiryDuration { get; init; }

    /// <summary>
    /// The current status of the memory.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusBedrockAgentcoreControlMemory Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for failure if the memory is in a failed state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The timestamp when the memory was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the memory was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of memory strategies associated with this memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategies")]
    public IReadOnlyList<MemoryStrategy>? Strategies { get; init; }

    /// <summary>
    /// The indexed metadata keys for this memory. Only indexed keys can be used in metadata filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexedKeys")]
    public IReadOnlyList<IndexedKey>? IndexedKeys { get; init; }

    /// <summary>
    /// The namespace variable key definitions for this memory. Namespace keys define custom variables used in namespaceTemplates with optional validation rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceKeys")]
    public IReadOnlyList<NamespaceKeyEntry>? NamespaceKeys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamDeliveryResources")]
    public StreamDeliveryResources? StreamDeliveryResources { get; init; }

    /// <summary>
    /// ARN of the resource managing this memory (e.g. a harness). When set, strategy modifications and deletion are only allowed through the managing resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedByResourceArn")]
    public string? ManagedByResourceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentcoreControlMemoryAmazonBedrockOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && MemoryExecutionRoleArn.ValueEquals(other.MemoryExecutionRoleArn)
            && EventExpiryDuration.ValueEquals(other.EventExpiryDuration)
            && Status.ValueEquals(other.Status)
            && FailureReason.ValueEquals(other.FailureReason)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Strategies.ValueEquals(other.Strategies)
            && IndexedKeys.ValueEquals(other.IndexedKeys)
            && NamespaceKeys.ValueEquals(other.NamespaceKeys)
            && StreamDeliveryResources.ValueEquals(other.StreamDeliveryResources)
            && ManagedByResourceArn.ValueEquals(other.ManagedByResourceArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(MemoryExecutionRoleArn);
        hash.AddValue(EventExpiryDuration);
        hash.AddValue(Status);
        hash.AddValue(FailureReason);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Strategies);
        hash.AddValue(IndexedKeys);
        hash.AddValue(NamespaceKeys);
        hash.AddValue(StreamDeliveryResources);
        hash.AddValue(ManagedByResourceArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
