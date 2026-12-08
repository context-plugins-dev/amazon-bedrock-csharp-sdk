using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvokeBlueprintOptimizationAsyncRequest
{
    [JsonPropertyName("blueprint")]
    public required BlueprintOptimizationObject Blueprint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of Blueprint Optimization Samples
    /// </summary>
    [JsonPropertyName("samples")]
    public required IReadOnlyList<BlueprintOptimizationSample> Samples
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputConfiguration")]
    public required BlueprintOptimizationOutputConfiguration OutputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Data automation profile ARN
    /// </summary>
    [JsonPropertyName("dataAutomationProfileArn")]
    public required string DataAutomationProfileArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionConfiguration")]
    public EncryptionConfiguration? EncryptionConfiguration { get; init; }

    /// <summary>
    /// List of tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<BedrockDataAutomationTag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvokeBlueprintOptimizationAsyncRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Blueprint.ValueEquals(other.Blueprint)
            && Samples.ValueEquals(other.Samples)
            && OutputConfiguration.ValueEquals(other.OutputConfiguration)
            && DataAutomationProfileArn.ValueEquals(other.DataAutomationProfileArn)
            && EncryptionConfiguration.ValueEquals(other.EncryptionConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Blueprint);
        hash.AddValue(Samples);
        hash.AddValue(OutputConfiguration);
        hash.AddValue(DataAutomationProfileArn);
        hash.AddValue(EncryptionConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
