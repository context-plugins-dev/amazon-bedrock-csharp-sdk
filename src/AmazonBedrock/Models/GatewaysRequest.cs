using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GatewaysRequest
{
    /// <summary>
    /// The name of the gateway. The name must be unique within your account.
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
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that provides permissions for the gateway to access Amazon Web Services services.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol type for the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolType")]
    public ProtocolTypeGatewaysRequestVariantGlsbuq? ProtocolType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolConfiguration")]
    public GatewayProtocolConfiguration? ProtocolConfiguration { get; init; }

    /// <summary>
    /// The type of authorizer to use for the gateway. CUSTOM_JWT - Authorize with a bearer token. AWS_IAM - Authorize with your Amazon Web Services IAM credentials. NONE - No authorization
    /// </summary>
    [JsonPropertyName("authorizerType")]
    public required AuthorizerTypeGatewaysRequest AuthorizerType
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

    /// <summary>
    /// A list of configuration settings for a gateway interceptor. Gateway interceptors allow custom code to be invoked during gateway invocations.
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

    /// <summary>
    /// A map of key-value pairs to associate with the gateway as metadata tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainOverride")]
    public DomainOverride? DomainOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewaysRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ClientToken.ValueEquals(other.ClientToken)
            && RoleArn.ValueEquals(other.RoleArn)
            && ProtocolType.ValueEquals(other.ProtocolType)
            && ProtocolConfiguration.ValueEquals(other.ProtocolConfiguration)
            && AuthorizerType.ValueEquals(other.AuthorizerType)
            && AuthorizerConfiguration.ValueEquals(other.AuthorizerConfiguration)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && InterceptorConfigurations.ValueEquals(other.InterceptorConfigurations)
            && PolicyEngineConfiguration.ValueEquals(other.PolicyEngineConfiguration)
            && ExceptionLevel.ValueEquals(other.ExceptionLevel)
            && Tags.ValueEquals(other.Tags)
            && DomainOverride.ValueEquals(other.DomainOverride)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ClientToken);
        hash.AddValue(RoleArn);
        hash.AddValue(ProtocolType);
        hash.AddValue(ProtocolConfiguration);
        hash.AddValue(AuthorizerType);
        hash.AddValue(AuthorizerConfiguration);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(InterceptorConfigurations);
        hash.AddValue(PolicyEngineConfiguration);
        hash.AddValue(ExceptionLevel);
        hash.AddValue(Tags);
        hash.AddValue(DomainOverride);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
