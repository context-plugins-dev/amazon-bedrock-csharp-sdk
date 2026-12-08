using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetCodeInterpreterResponse
{
    /// <summary>
    /// The unique identifier of the code interpreter.
    /// </summary>
    [JsonPropertyName("codeInterpreterId")]
    public required string CodeInterpreterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the code interpreter.
    /// </summary>
    [JsonPropertyName("codeInterpreterArn")]
    public required string CodeInterpreterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the code interpreter.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the code interpreter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The IAM role ARN that provides permissions for the code interpreter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    [JsonPropertyName("networkConfiguration")]
    public required CodeInterpreterNetworkConfiguration NetworkConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the code interpreter.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockCodeInterpretersApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of certificates configured for the code interpreter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificates")]
    public IReadOnlyList<Certificate>? Certificates { get; init; }

    /// <summary>
    /// The file system configurations mounted into the code interpreter. Each entry describes an access point and its mount path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<ToolsFileSystemConfiguration>? FilesystemConfigurations { get; init; }

    /// <summary>
    /// The reason for failure if the code interpreter is in a failed state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The timestamp when the code interpreter was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the code interpreter was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCodeInterpreterResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CodeInterpreterId.ValueEquals(other.CodeInterpreterId)
            && CodeInterpreterArn.ValueEquals(other.CodeInterpreterArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && Status.ValueEquals(other.Status)
            && Certificates.ValueEquals(other.Certificates)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && FailureReason.ValueEquals(other.FailureReason)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CodeInterpreterId);
        hash.AddValue(CodeInterpreterArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(Status);
        hash.AddValue(Certificates);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(FailureReason);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
