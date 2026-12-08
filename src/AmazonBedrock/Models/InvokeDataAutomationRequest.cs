using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvokeDataAutomationRequest
{
    [JsonPropertyName("inputConfiguration")]
    public required SyncInputConfiguration InputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataAutomationConfiguration")]
    public DataAutomationConfiguration? DataAutomationConfiguration { get; init; }

    /// <summary>
    /// Blueprint list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprints")]
    public IReadOnlyList<BedrockDataAutomationRuntimeBlueprint>? Blueprints { get; init; }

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
    public BedrockDataAutomationRuntimeEncryptionConfiguration? EncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfiguration")]
    public BedrockDataAutomationRuntimeOutputConfiguration? OutputConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvokeDataAutomationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputConfiguration.ValueEquals(other.InputConfiguration)
            && DataAutomationConfiguration.ValueEquals(other.DataAutomationConfiguration)
            && Blueprints.ValueEquals(other.Blueprints)
            && DataAutomationProfileArn.ValueEquals(other.DataAutomationProfileArn)
            && EncryptionConfiguration.ValueEquals(other.EncryptionConfiguration)
            && OutputConfiguration.ValueEquals(other.OutputConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputConfiguration);
        hash.AddValue(DataAutomationConfiguration);
        hash.AddValue(Blueprints);
        hash.AddValue(DataAutomationProfileArn);
        hash.AddValue(EncryptionConfiguration);
        hash.AddValue(OutputConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
