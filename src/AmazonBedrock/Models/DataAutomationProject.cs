using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataAutomationProject
{
    [JsonPropertyName("projectArn")]
    public required string ProjectArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    [JsonPropertyName("lastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    [JsonPropertyName("projectName")]
    public required string ProjectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectStage")]
    public ProjectStage? ProjectStage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectType")]
    public ProjectType? ProjectType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectDescription")]
    public string? ProjectDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standardOutputConfiguration")]
    public StandardOutputConfiguration? StandardOutputConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOutputConfiguration")]
    public CustomOutputConfiguration? CustomOutputConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideConfiguration")]
    public OverrideConfiguration? OverrideConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataAutomationLibraryConfiguration")]
    public DataAutomationLibraryConfiguration? DataAutomationLibraryConfiguration { get; init; }

    [JsonPropertyName("status")]
    public required StatusAmazonBedrockDataAutomationProjectsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAutomationProject? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProjectArn.ValueEquals(other.ProjectArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && ProjectName.ValueEquals(other.ProjectName)
            && ProjectStage.ValueEquals(other.ProjectStage)
            && ProjectType.ValueEquals(other.ProjectType)
            && ProjectDescription.ValueEquals(other.ProjectDescription)
            && StandardOutputConfiguration.ValueEquals(other.StandardOutputConfiguration)
            && CustomOutputConfiguration.ValueEquals(other.CustomOutputConfiguration)
            && OverrideConfiguration.ValueEquals(other.OverrideConfiguration)
            && DataAutomationLibraryConfiguration.ValueEquals(other.DataAutomationLibraryConfiguration)
            && Status.ValueEquals(other.Status)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && KmsEncryptionContext.ValueEquals(other.KmsEncryptionContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProjectArn);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(ProjectName);
        hash.AddValue(ProjectStage);
        hash.AddValue(ProjectType);
        hash.AddValue(ProjectDescription);
        hash.AddValue(StandardOutputConfiguration);
        hash.AddValue(CustomOutputConfiguration);
        hash.AddValue(OverrideConfiguration);
        hash.AddValue(DataAutomationLibraryConfiguration);
        hash.AddValue(Status);
        hash.AddValue(KmsKeyId);
        hash.AddValue(KmsEncryptionContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
