using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record Blueprint
{
    [JsonPropertyName("blueprintArn")]
    public required string BlueprintArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("schema")]
    public required string Schema
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public required TypeAmazonBedrockBlueprintsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    [JsonPropertyName("lastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    [JsonPropertyName("blueprintName")]
    public required string BlueprintName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintVersion")]
    public string? BlueprintVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueprintStage")]
    public BlueprintStage? BlueprintStage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsEncryptionContext")]
    public IReadOnlyDictionary<string, string>? KmsEncryptionContext
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optimizationSamples")]
    public IReadOnlyList<BlueprintOptimizationSample>? OptimizationSamples { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optimizationTime")]
    public DateTimeOffset? OptimizationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Blueprint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BlueprintArn.ValueEquals(other.BlueprintArn)
            && Schema.ValueEquals(other.Schema)
            && Type.ValueEquals(other.Type)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && BlueprintName.ValueEquals(other.BlueprintName)
            && BlueprintVersion.ValueEquals(other.BlueprintVersion)
            && BlueprintStage.ValueEquals(other.BlueprintStage)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && KmsEncryptionContext.ValueEquals(other.KmsEncryptionContext)
            && OptimizationSamples.ValueEquals(other.OptimizationSamples)
            && OptimizationTime.ValueEquals(other.OptimizationTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BlueprintArn);
        hash.AddValue(Schema);
        hash.AddValue(Type);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(BlueprintName);
        hash.AddValue(BlueprintVersion);
        hash.AddValue(BlueprintStage);
        hash.AddValue(KmsKeyId);
        hash.AddValue(KmsEncryptionContext);
        hash.AddValue(OptimizationSamples);
        hash.AddValue(OptimizationTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
