using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BrowsersSessionsStartRequest
{
    /// <summary>
    /// The name of the browser session. This name helps you identify and manage the session. The name does not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The duration in seconds (time-to-live) after which the session automatically terminates, regardless of ongoing activity. Defaults to 3600 seconds (1 hour). Recommended minimum: 60 seconds. Maximum allowed: 28,800 seconds (8 hours).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionTimeoutSeconds")]
    public int? SessionTimeoutSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("viewPort")]
    public ViewPort? ViewPort { get; init; }

    /// <summary>
    /// A list of browser extensions to load into the browser session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<BrowserExtension>? Extensions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileConfiguration")]
    public BrowserProfileConfiguration? ProfileConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyConfiguration")]
    public ProxyConfiguration? ProxyConfiguration { get; init; }

    /// <summary>
    /// A list of files containing enterprise policies for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enterprisePolicies")]
    public IReadOnlyList<BrowserEnterprisePolicy>? EnterprisePolicies { get; init; }

    /// <summary>
    /// A list of certificates to install in the browser session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificates")]
    public IReadOnlyList<Certificate>? Certificates { get; init; }

    /// <summary>
    /// The file system configurations to mount into the browser session. Use these configurations to mount your own Amazon Simple Storage Service (Amazon S3) Files or Amazon Elastic File System (Amazon EFS) access points. Your session can then read and write your data. If you don't specify this field, no additional file systems are mounted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<ToolsFileSystemConfiguration>? FilesystemConfigurations { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock AgentCore ignores the request, but does not return an error. This parameter helps prevent the creation of duplicate sessions if there are temporary network issues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrowsersSessionsStartRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && SessionTimeoutSeconds.ValueEquals(other.SessionTimeoutSeconds)
            && ViewPort.ValueEquals(other.ViewPort)
            && Extensions.ValueEquals(other.Extensions)
            && ProfileConfiguration.ValueEquals(other.ProfileConfiguration)
            && ProxyConfiguration.ValueEquals(other.ProxyConfiguration)
            && EnterprisePolicies.ValueEquals(other.EnterprisePolicies)
            && Certificates.ValueEquals(other.Certificates)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(SessionTimeoutSeconds);
        hash.AddValue(ViewPort);
        hash.AddValue(Extensions);
        hash.AddValue(ProfileConfiguration);
        hash.AddValue(ProxyConfiguration);
        hash.AddValue(EnterprisePolicies);
        hash.AddValue(Certificates);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
