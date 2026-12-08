using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetBrowserResponse
{
    /// <summary>
    /// The unique identifier of the browser.
    /// </summary>
    [JsonPropertyName("browserId")]
    public required string BrowserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the browser.
    /// </summary>
    [JsonPropertyName("browserArn")]
    public required string BrowserArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the browser.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The IAM role ARN that provides permissions for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    [JsonPropertyName("networkConfiguration")]
    public required BrowserNetworkConfiguration NetworkConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recording")]
    public RecordingConfig? Recording { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("browserSigning")]
    public BrowserSigningConfigOutput? BrowserSigning { get; init; }

    /// <summary>
    /// The list of enterprise policy files configured for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enterprisePolicies")]
    public IReadOnlyList<BedrockAgentcoreControlBrowserEnterprisePolicy>? EnterprisePolicies { get; init; }

    /// <summary>
    /// The list of certificates configured for the browser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificates")]
    public IReadOnlyList<Certificate>? Certificates { get; init; }

    /// <summary>
    /// The file system configurations mounted into the browser. Each entry describes an access point and its mount path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filesystemConfigurations")]
    public IReadOnlyList<ToolsFileSystemConfiguration>? FilesystemConfigurations { get; init; }

    /// <summary>
    /// The current status of the browser.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockBrowsersApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for failure if the browser is in a failed state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The timestamp when the browser was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the browser was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBrowserResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrowserId.ValueEquals(other.BrowserId)
            && BrowserArn.ValueEquals(other.BrowserArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && Recording.ValueEquals(other.Recording)
            && BrowserSigning.ValueEquals(other.BrowserSigning)
            && EnterprisePolicies.ValueEquals(other.EnterprisePolicies)
            && Certificates.ValueEquals(other.Certificates)
            && FilesystemConfigurations.ValueEquals(other.FilesystemConfigurations)
            && Status.ValueEquals(other.Status)
            && FailureReason.ValueEquals(other.FailureReason)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrowserId);
        hash.AddValue(BrowserArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(Recording);
        hash.AddValue(BrowserSigning);
        hash.AddValue(EnterprisePolicies);
        hash.AddValue(Certificates);
        hash.AddValue(FilesystemConfigurations);
        hash.AddValue(Status);
        hash.AddValue(FailureReason);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
