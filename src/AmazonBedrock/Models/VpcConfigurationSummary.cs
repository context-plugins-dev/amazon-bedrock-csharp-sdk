using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record VpcConfigurationSummary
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
    /// Additional detail about the current status, such as the cause of a failure.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
