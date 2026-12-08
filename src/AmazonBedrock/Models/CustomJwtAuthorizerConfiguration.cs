using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CustomJwtAuthorizerConfiguration
{
    /// <summary>
    /// This URL is used to fetch OpenID Connect configuration or authorization server metadata for validating incoming tokens.
    /// </summary>
    [JsonPropertyName("discoveryUrl")]
    public required string DiscoveryUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Represents individual audience values that are validated in the incoming JWT token validation process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAudience")]
    public IReadOnlyList<string>? AllowedAudience { get; init; }

    /// <summary>
    /// Represents individual client IDs that are validated in the incoming JWT token validation process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedClients")]
    public IReadOnlyList<string>? AllowedClients { get; init; }

    /// <summary>
    /// An array of scopes that are allowed to access the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedScopes")]
    public IReadOnlyList<string>? AllowedScopes { get; init; }

    /// <summary>
    /// A map that associates each scope in allowedScopes with a corresponding advertised scope value. The advertised scope appears in OAuth protected resource metadata and WWW-Authenticate response headers. Use this parameter when the scope that clients request from your identity provider differs from the scope in the validated token. Each key is a scope from allowedScopes that the service uses for token validation. Each value is the corresponding scope that the service advertises to clients. Scopes without a mapping entry appear unchanged to clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("advertisedScopeMapping")]
    public IReadOnlyDictionary<string, string>? AdvertisedScopeMapping
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An array of objects that define a custom claim validation name, value, and operation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customClaims")]
    public IReadOnlyList<CustomClaimValidationType>? CustomClaims { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateEndpoint")]
    public PrivateEndpoint? PrivateEndpoint { get; init; }

    /// <summary>
    /// The private endpoint overrides for the custom JWT authorizer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateEndpointOverrides")]
    public IReadOnlyList<PrivateEndpointOverride>? PrivateEndpointOverrides { get; init; }

    /// <summary>
    /// The private certificate authority (CA) configurations for the identity provider. Use this to have AgentCore Identity trust a private CA when establishing TLS connections to identity provider endpoints. You can specify only one certificate authority configuration in this list. Provide the certificate by reference to an Amazon S3 object or an Amazon Web Services Secrets Manager secret. You can use this only together with privateEndpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateConfigurations")]
    public IReadOnlyList<CertificateConfiguration>? CertificateConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedWorkloadConfiguration")]
    public AllowedWorkloadConfiguration? AllowedWorkloadConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomJwtAuthorizerConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DiscoveryUrl.ValueEquals(other.DiscoveryUrl)
            && AllowedAudience.ValueEquals(other.AllowedAudience)
            && AllowedClients.ValueEquals(other.AllowedClients)
            && AllowedScopes.ValueEquals(other.AllowedScopes)
            && AdvertisedScopeMapping.ValueEquals(other.AdvertisedScopeMapping)
            && CustomClaims.ValueEquals(other.CustomClaims)
            && PrivateEndpoint.ValueEquals(other.PrivateEndpoint)
            && PrivateEndpointOverrides.ValueEquals(other.PrivateEndpointOverrides)
            && CertificateConfigurations.ValueEquals(other.CertificateConfigurations)
            && AllowedWorkloadConfiguration.ValueEquals(other.AllowedWorkloadConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DiscoveryUrl);
        hash.AddValue(AllowedAudience);
        hash.AddValue(AllowedClients);
        hash.AddValue(AllowedScopes);
        hash.AddValue(AdvertisedScopeMapping);
        hash.AddValue(CustomClaims);
        hash.AddValue(PrivateEndpoint);
        hash.AddValue(PrivateEndpointOverrides);
        hash.AddValue(CertificateConfigurations);
        hash.AddValue(AllowedWorkloadConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
