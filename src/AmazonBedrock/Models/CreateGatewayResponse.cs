using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateGatewayResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created gateway.
    /// </summary>
    [JsonPropertyName("gatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the created gateway.
    /// </summary>
    [JsonPropertyName("gatewayId")]
    public required string GatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL endpoint for the created gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayUrl")]
    public string? GatewayUrl { get; init; }

    /// <summary>
    /// The timestamp when the gateway was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the gateway was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The current status of the gateway.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockGatewaysApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reasons for the current status of the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReasons")]
    public IReadOnlyList<string>? StatusReasons { get; init; }

    /// <summary>
    /// The name of the gateway.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role associated with the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The protocol type of the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolType")]
    public ProtocolType? ProtocolType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolConfiguration")]
    public GatewayProtocolConfiguration? ProtocolConfiguration { get; init; }

    /// <summary>
    /// The type of authorizer used by the gateway.
    /// </summary>
    [JsonPropertyName("authorizerType")]
    public required AuthorizerType AuthorizerType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfiguration")]
    public AuthorizerConfiguration? AuthorizerConfiguration { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt data associated with the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customTransformConfiguration")]
    public CustomTransformConfiguration? CustomTransformConfiguration { get; init; }

    /// <summary>
    /// The list of interceptor configurations for the created gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interceptorConfigurations")]
    public IReadOnlyList<GatewayInterceptorConfiguration>? InterceptorConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyEngineConfiguration")]
    public GatewayPolicyEngineConfiguration? PolicyEngineConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadIdentityDetails")]
    public WorkloadIdentityDetails? WorkloadIdentityDetails { get; init; }

    /// <summary>
    /// The level of detail in error messages returned when invoking the gateway. If the value is DEBUG, granular exception messages are returned to help a user debug the gateway. If the value is omitted, a generic error message is returned to the end user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exceptionLevel")]
    public ExceptionLevel? ExceptionLevel { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services WAF web ACL associated with the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webAclArn")]
    public string? WebAclArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wafConfiguration")]
    public WafConfiguration? WafConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainOverride")]
    public DomainOverride? DomainOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateGatewayResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GatewayArn.ValueEquals(other.GatewayArn)
            && GatewayId.ValueEquals(other.GatewayId)
            && GatewayUrl.ValueEquals(other.GatewayUrl)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Status.ValueEquals(other.Status)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && RoleArn.ValueEquals(other.RoleArn)
            && ProtocolType.ValueEquals(other.ProtocolType)
            && ProtocolConfiguration.ValueEquals(other.ProtocolConfiguration)
            && AuthorizerType.ValueEquals(other.AuthorizerType)
            && AuthorizerConfiguration.ValueEquals(other.AuthorizerConfiguration)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && CustomTransformConfiguration.ValueEquals(other.CustomTransformConfiguration)
            && InterceptorConfigurations.ValueEquals(other.InterceptorConfigurations)
            && PolicyEngineConfiguration.ValueEquals(other.PolicyEngineConfiguration)
            && WorkloadIdentityDetails.ValueEquals(other.WorkloadIdentityDetails)
            && ExceptionLevel.ValueEquals(other.ExceptionLevel)
            && WebAclArn.ValueEquals(other.WebAclArn)
            && WafConfiguration.ValueEquals(other.WafConfiguration)
            && DomainOverride.ValueEquals(other.DomainOverride)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GatewayArn);
        hash.AddValue(GatewayId);
        hash.AddValue(GatewayUrl);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Status);
        hash.AddValue(StatusReasons);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(RoleArn);
        hash.AddValue(ProtocolType);
        hash.AddValue(ProtocolConfiguration);
        hash.AddValue(AuthorizerType);
        hash.AddValue(AuthorizerConfiguration);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(CustomTransformConfiguration);
        hash.AddValue(InterceptorConfigurations);
        hash.AddValue(PolicyEngineConfiguration);
        hash.AddValue(WorkloadIdentityDetails);
        hash.AddValue(ExceptionLevel);
        hash.AddValue(WebAclArn);
        hash.AddValue(WafConfiguration);
        hash.AddValue(DomainOverride);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
