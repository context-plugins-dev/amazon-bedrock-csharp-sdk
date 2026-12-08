using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvokeDataAutomationAsyncRequest
{
    /// <summary>
    /// Idempotency token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonPropertyName("inputConfiguration")]
    public required BedrockDataAutomationRuntimeInputConfiguration InputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputConfiguration")]
    public required BedrockDataAutomationRuntimeOutputConfiguration OutputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataAutomationConfiguration")]
    public DataAutomationConfiguration? DataAutomationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionConfiguration")]
    public BedrockDataAutomationRuntimeEncryptionConfiguration? EncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationConfiguration")]
    public NotificationConfiguration? NotificationConfiguration { get; init; }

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

    /// <summary>
    /// List of tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<BedrockDataAutomationRuntimeTag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvokeDataAutomationAsyncRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && InputConfiguration.ValueEquals(other.InputConfiguration)
            && OutputConfiguration.ValueEquals(other.OutputConfiguration)
            && DataAutomationConfiguration.ValueEquals(other.DataAutomationConfiguration)
            && EncryptionConfiguration.ValueEquals(other.EncryptionConfiguration)
            && NotificationConfiguration.ValueEquals(other.NotificationConfiguration)
            && Blueprints.ValueEquals(other.Blueprints)
            && DataAutomationProfileArn.ValueEquals(other.DataAutomationProfileArn)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(InputConfiguration);
        hash.AddValue(OutputConfiguration);
        hash.AddValue(DataAutomationConfiguration);
        hash.AddValue(EncryptionConfiguration);
        hash.AddValue(NotificationConfiguration);
        hash.AddValue(Blueprints);
        hash.AddValue(DataAutomationProfileArn);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
