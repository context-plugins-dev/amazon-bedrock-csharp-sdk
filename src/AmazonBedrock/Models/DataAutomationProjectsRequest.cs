using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataAutomationProjectsRequest
{
    [JsonPropertyName("projectName")]
    public required string ProjectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectDescription")]
    public string? ProjectDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectStage")]
    public ProjectStage? ProjectStage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectType")]
    public ProjectType? ProjectType { get; init; }

    [JsonPropertyName("standardOutputConfiguration")]
    public required StandardOutputConfiguration StandardOutputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOutputConfiguration")]
    public CustomOutputConfiguration? CustomOutputConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideConfiguration")]
    public OverrideConfiguration? OverrideConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataAutomationLibraryConfiguration")]
    public DataAutomationLibraryConfiguration? DataAutomationLibraryConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionConfiguration")]
    public EncryptionConfiguration? EncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<BedrockDataAutomationTag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAutomationProjectsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProjectName.ValueEquals(other.ProjectName)
            && ProjectDescription.ValueEquals(other.ProjectDescription)
            && ProjectStage.ValueEquals(other.ProjectStage)
            && ProjectType.ValueEquals(other.ProjectType)
            && StandardOutputConfiguration.ValueEquals(other.StandardOutputConfiguration)
            && CustomOutputConfiguration.ValueEquals(other.CustomOutputConfiguration)
            && OverrideConfiguration.ValueEquals(other.OverrideConfiguration)
            && DataAutomationLibraryConfiguration.ValueEquals(other.DataAutomationLibraryConfiguration)
            && ClientToken.ValueEquals(other.ClientToken)
            && EncryptionConfiguration.ValueEquals(other.EncryptionConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProjectName);
        hash.AddValue(ProjectDescription);
        hash.AddValue(ProjectStage);
        hash.AddValue(ProjectType);
        hash.AddValue(StandardOutputConfiguration);
        hash.AddValue(CustomOutputConfiguration);
        hash.AddValue(OverrideConfiguration);
        hash.AddValue(DataAutomationLibraryConfiguration);
        hash.AddValue(ClientToken);
        hash.AddValue(EncryptionConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
