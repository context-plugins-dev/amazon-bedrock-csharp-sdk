using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetBrowserSessionResponse
{
    /// <summary>
    /// The identifier of the browser.
    /// </summary>
    [JsonPropertyName("browserIdentifier")]
    public required string BrowserIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the browser session.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the browser session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The time at which the browser session was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("viewPort")]
    public ViewPort? ViewPort { get; init; }

    /// <summary>
    /// The list of browser extensions that are configured in the browser session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<BrowserExtension>? Extensions { get; init; }

    /// <summary>
    /// A list of files containing enterprise policies for the browser session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enterprisePolicies")]
    public IReadOnlyList<BrowserEnterprisePolicy>? EnterprisePolicies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileConfiguration")]
    public BrowserProfileConfiguration? ProfileConfiguration { get; init; }

    /// <summary>
    /// The timeout period for the browser session in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionTimeoutSeconds")]
    public int? SessionTimeoutSeconds { get; init; }

    /// <summary>
    /// The current status of the browser session. Possible values include ACTIVE, STOPPING, and STOPPED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusReady? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streams")]
    public BrowserSessionStream? Streams { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyConfiguration")]
    public ProxyConfiguration? ProxyConfiguration { get; init; }

    /// <summary>
    /// The list of certificates installed in the browser session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificates")]
    public IReadOnlyList<Certificate>? Certificates { get; init; }

    /// <summary>
    /// The file system configurations for the browser session. Each entry describes an access point and its mount path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<ToolsFileSystemConfiguration>? FilesystemConfigurations { get; init; }

    /// <summary>
    /// The artifact containing the session replay information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionReplayArtifact")]
    public string? SessionReplayArtifact { get; init; }

    /// <summary>
    /// The time at which the browser session was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBrowserSessionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrowserIdentifier.ValueEquals(other.BrowserIdentifier)
            && SessionId.ValueEquals(other.SessionId)
            && Name.ValueEquals(other.Name)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ViewPort.ValueEquals(other.ViewPort)
            && Extensions.ValueEquals(other.Extensions)
            && EnterprisePolicies.ValueEquals(other.EnterprisePolicies)
            && ProfileConfiguration.ValueEquals(other.ProfileConfiguration)
            && SessionTimeoutSeconds.ValueEquals(other.SessionTimeoutSeconds)
            && Status.ValueEquals(other.Status)
            && Streams.ValueEquals(other.Streams)
            && ProxyConfiguration.ValueEquals(other.ProxyConfiguration)
            && Certificates.ValueEquals(other.Certificates)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && SessionReplayArtifact.ValueEquals(other.SessionReplayArtifact)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrowserIdentifier);
        hash.AddValue(SessionId);
        hash.AddValue(Name);
        hash.AddValue(CreatedAt);
        hash.AddValue(ViewPort);
        hash.AddValue(Extensions);
        hash.AddValue(EnterprisePolicies);
        hash.AddValue(ProfileConfiguration);
        hash.AddValue(SessionTimeoutSeconds);
        hash.AddValue(Status);
        hash.AddValue(Streams);
        hash.AddValue(ProxyConfiguration);
        hash.AddValue(Certificates);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(SessionReplayArtifact);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
