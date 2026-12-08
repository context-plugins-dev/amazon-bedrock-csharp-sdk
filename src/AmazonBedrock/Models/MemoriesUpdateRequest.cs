using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoriesUpdateRequest
{
    /// <summary>
    /// A client token is used for keeping track of idempotent requests. It can contain a session id which can be around 250 chars, combined with a unique Amazon Web Services identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The updated description of the AgentCore Memory resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The number of days after which memory events expire, between 7 and 3650 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventExpiryDuration")]
    public int? EventExpiryDuration { get; init; }

    /// <summary>
    /// The ARN of the IAM role that provides permissions for the AgentCore Memory resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryExecutionRoleArn")]
    public string? MemoryExecutionRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryStrategies")]
    public ModifyMemoryStrategies? MemoryStrategies { get; init; }

    /// <summary>
    /// Additional metadata keys to index. Previously indexed keys cannot be removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addIndexedKeys")]
    public IReadOnlyList<IndexedKey>? AddIndexedKeys { get; init; }

    /// <summary>
    /// The namespace variable key definitions with validation rules for this memory. This value fully replaces the existing set — any key you omit is removed. Any referenced namespaceKey omission will throw ValidationException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceKeys")]
    public IReadOnlyList<NamespaceKeyEntry>? NamespaceKeys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamDeliveryResources")]
    public StreamDeliveryResources? StreamDeliveryResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoriesUpdateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && EventExpiryDuration.ValueEquals(other.EventExpiryDuration)
            && MemoryExecutionRoleArn.ValueEquals(other.MemoryExecutionRoleArn)
            && MemoryStrategies.ValueEquals(other.MemoryStrategies)
            && AddIndexedKeys.ValueEquals(other.AddIndexedKeys)
            && NamespaceKeys.ValueEquals(other.NamespaceKeys)
            && StreamDeliveryResources.ValueEquals(other.StreamDeliveryResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(EventExpiryDuration);
        hash.AddValue(MemoryExecutionRoleArn);
        hash.AddValue(MemoryStrategies);
        hash.AddValue(AddIndexedKeys);
        hash.AddValue(NamespaceKeys);
        hash.AddValue(StreamDeliveryResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
