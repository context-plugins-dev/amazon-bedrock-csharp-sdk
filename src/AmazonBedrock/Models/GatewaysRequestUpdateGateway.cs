using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GatewaysRequestUpdateGateway
{
    /// <summary>
    /// The name of the gateway. This name must be the same as the one when the gateway was created.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated description for the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The updated IAM role ARN that provides permissions for the gateway.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated protocol type for the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolType")]
    public ProtocolTypeVariantBagima? ProtocolType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolConfiguration")]
    public GatewayProtocolConfiguration? ProtocolConfiguration { get; init; }

    /// <summary>
    /// The updated authorizer type for the gateway.
    /// </summary>
    [JsonPropertyName("authorizerType")]
    public required AuthorizerTypeVariantNfnbwy AuthorizerType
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
    /// The updated ARN of the KMS key used to encrypt the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customTransformConfiguration")]
    public CustomTransformConfiguration? CustomTransformConfiguration { get; init; }

    /// <summary>
    /// The updated interceptor configurations for the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interceptorConfigurations")]
    public IReadOnlyList<GatewayInterceptorConfiguration>? InterceptorConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyEngineConfiguration")]
    public GatewayPolicyEngineConfiguration? PolicyEngineConfiguration { get; init; }

    /// <summary>
    /// The level of detail in error messages returned when invoking the gateway. If the value is DEBUG, granular exception messages are returned to help a user debug the gateway. If the value is omitted, a generic error message is returned to the end user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exceptionLevel")]
    public ExceptionLevel? ExceptionLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wafConfiguration")]
    public WafConfiguration? WafConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainOverride")]
    public DomainOverride? DomainOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewaysRequestUpdateGateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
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
            && ExceptionLevel.ValueEquals(other.ExceptionLevel)
            && WafConfiguration.ValueEquals(other.WafConfiguration)
            && DomainOverride.ValueEquals(other.DomainOverride)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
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
        hash.AddValue(ExceptionLevel);
        hash.AddValue(WafConfiguration);
        hash.AddValue(DomainOverride);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
