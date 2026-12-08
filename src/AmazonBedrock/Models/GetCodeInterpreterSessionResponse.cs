using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetCodeInterpreterSessionResponse
{
    /// <summary>
    /// The identifier of the code interpreter.
    /// </summary>
    [JsonPropertyName("codeInterpreterIdentifier")]
    public required string CodeInterpreterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the code interpreter session.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the code interpreter session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The time at which the code interpreter session was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timeout period for the code interpreter session in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionTimeoutSeconds")]
    public int? SessionTimeoutSeconds { get; init; }

    /// <summary>
    /// The current status of the code interpreter session. Possible values include ACTIVE, STOPPING, and STOPPED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusTerminated? Status { get; init; }

    /// <summary>
    /// The list of certificates installed in the code interpreter session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificates")]
    public IReadOnlyList<Certificate>? Certificates { get; init; }

    /// <summary>
    /// The file system configurations for the code interpreter session. Each entry describes an access point and its mount path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<ToolsFileSystemConfiguration>? FilesystemConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCodeInterpreterSessionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CodeInterpreterIdentifier.ValueEquals(other.CodeInterpreterIdentifier)
            && SessionId.ValueEquals(other.SessionId)
            && Name.ValueEquals(other.Name)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && SessionTimeoutSeconds.ValueEquals(other.SessionTimeoutSeconds)
            && Status.ValueEquals(other.Status)
            && Certificates.ValueEquals(other.Certificates)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CodeInterpreterIdentifier);
        hash.AddValue(SessionId);
        hash.AddValue(Name);
        hash.AddValue(CreatedAt);
        hash.AddValue(SessionTimeoutSeconds);
        hash.AddValue(Status);
        hash.AddValue(Certificates);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
