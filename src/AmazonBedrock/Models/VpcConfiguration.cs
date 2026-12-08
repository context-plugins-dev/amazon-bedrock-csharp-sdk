using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record VpcConfiguration
{
    /// <summary>
    /// The unique identifier of the VPC configuration.
    /// </summary>
    [JsonPropertyName("vpcConfigurationId")]
    public required string VpcConfigurationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current lifecycle status of the VPC configuration.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantJpmgtq Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional detail about the current status, such as the cause of a CREATE_FAILED or DELETE_FAILED status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The identifier of the VPC that the knowledge base connects through to reach the resource.
    /// </summary>
    [JsonPropertyName("vpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subnets that the knowledge base uses to connect to the resource.
    /// </summary>
    [JsonPropertyName("subnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The private IPv4 address or DNS name of the resource.
    /// </summary>
    [JsonPropertyName("resourceTarget")]
    public required string ResourceTarget
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port on which the resource is reached.
    /// </summary>
    [JsonPropertyName("port")]
    public required int Port { get; init; }

    /// <summary>
    /// The protocol used to connect to the resource.
    /// </summary>
    [JsonPropertyName("protocol")]
    public required Protocol Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies how the resource target is resolved.
    /// </summary>
    [JsonPropertyName("resolutionMode")]
    public required ResolutionMode ResolutionMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The HTTP Host header value sent when invoking the resource, if configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostHeader")]
    public string? HostHeader { get; init; }

    /// <summary>
    /// The expected TLS server name that the service matches against the Subject Alternative Names on the resource's TLS certificate. Present when protocol is HTTPS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tlsServerName")]
    public string? TlsServerName { get; init; }

    /// <summary>
    /// The human-readable name of the VPC configuration, if provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the VPC configuration, if provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The time at which the VPC configuration was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the VPC configuration was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcConfigurationId.ValueEquals(other.VpcConfigurationId)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && ResourceTarget.ValueEquals(other.ResourceTarget)
            && Port.ValueEquals(other.Port)
            && Protocol.ValueEquals(other.Protocol)
            && ResolutionMode.ValueEquals(other.ResolutionMode)
            && HostHeader.ValueEquals(other.HostHeader)
            && TlsServerName.ValueEquals(other.TlsServerName)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcConfigurationId);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(ResourceTarget);
        hash.AddValue(Port);
        hash.AddValue(Protocol);
        hash.AddValue(ResolutionMode);
        hash.AddValue(HostHeader);
        hash.AddValue(TlsServerName);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
