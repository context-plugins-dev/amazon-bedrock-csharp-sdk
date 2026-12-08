using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockDataAutomationRuntimeEncryptionConfiguration
{
    /// <summary>
    /// Customer KMS key used for encryption
    /// </summary>
    [JsonPropertyName("kmsKeyId")]
    public required string KmsKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// KMS encryption context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsEncryptionContext")]
    public IReadOnlyDictionary<string, string>? KmsEncryptionContext
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockDataAutomationRuntimeEncryptionConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KmsKeyId.ValueEquals(other.KmsKeyId)
            && KmsEncryptionContext.ValueEquals(other.KmsEncryptionContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KmsKeyId);
        hash.AddValue(KmsEncryptionContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
