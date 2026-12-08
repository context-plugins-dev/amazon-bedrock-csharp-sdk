using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record HarnessManagedMemoryConfiguration
{
    /// <summary>
    /// The ARN of the managed AgentCore Memory resource. Read-only on Get, ignored on Create/Update input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Strategy types to enable. Defaults to [SEMANTIC, SUMMARIZATION].
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategies")]
    public IReadOnlyList<StrategyHarnessManagedMemoryConfiguration>? Strategies { get; init; }

    /// <summary>
    /// Event retention in days. Defaults to 30.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventExpiryDuration")]
    public int? EventExpiryDuration { get; init; }

    /// <summary>
    /// Customer-managed KMS key. Defaults to Amazon Web Services-owned key. Not updatable after creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessManagedMemoryConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Strategies.ValueEquals(other.Strategies)
            && EventExpiryDuration.ValueEquals(other.EventExpiryDuration)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Strategies);
        hash.AddValue(EventExpiryDuration);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
