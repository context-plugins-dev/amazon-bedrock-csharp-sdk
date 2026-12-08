using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoriesCreateRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The name of the memory. The name must be unique within your account.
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
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the memory data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that provides permissions for the memory to access Amazon Web Services services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryExecutionRoleArn")]
    public string? MemoryExecutionRoleArn { get; init; }

    /// <summary>
    /// The number of days after which memory events expire, between 7 and 3650 days.
    /// </summary>
    [JsonPropertyName("eventExpiryDuration")]
    public required int EventExpiryDuration { get; init; }

    /// <summary>
    /// The memory strategies to use for this memory. Strategies define how information is extracted, processed, and consolidated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryStrategies")]
    public IReadOnlyList<MemoryStrategyInput>? MemoryStrategies { get; init; }

    /// <summary>
    /// Metadata keys to index for filtering. Once declared, indexed keys cannot be removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexedKeys")]
    public IReadOnlyList<IndexedKey>? IndexedKeys { get; init; }

    /// <summary>
    /// The namespace variable key definitions with optional validation rules. Use these namespaceKeys in namespaceTemplates to control namespace hierarchy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceKeys")]
    public IReadOnlyList<NamespaceKeyEntry>? NamespaceKeys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamDeliveryResources")]
    public StreamDeliveryResources? StreamDeliveryResources { get; init; }

    /// <summary>
    /// A map of tag keys and values to assign to an AgentCore Memory. Tags enable you to categorize your resources in different ways, for example, by purpose, owner, or environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoriesCreateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && MemoryExecutionRoleArn.ValueEquals(other.MemoryExecutionRoleArn)
            && EventExpiryDuration.ValueEquals(other.EventExpiryDuration)
            && MemoryStrategies.ValueEquals(other.MemoryStrategies)
            && IndexedKeys.ValueEquals(other.IndexedKeys)
            && NamespaceKeys.ValueEquals(other.NamespaceKeys)
            && StreamDeliveryResources.ValueEquals(other.StreamDeliveryResources)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(MemoryExecutionRoleArn);
        hash.AddValue(EventExpiryDuration);
        hash.AddValue(MemoryStrategies);
        hash.AddValue(IndexedKeys);
        hash.AddValue(NamespaceKeys);
        hash.AddValue(StreamDeliveryResources);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
