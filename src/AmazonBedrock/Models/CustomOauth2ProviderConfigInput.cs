using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CustomOauth2ProviderConfigInput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("oauthDiscovery")]
    public required Oauth2Discovery OauthDiscovery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client ID for the custom OAuth2 provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The client secret for the custom OAuth2 provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecret")]
    public string? ClientSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecretConfig")]
    public SecretReference? ClientSecretConfig { get; init; }

    /// <summary>
    /// The source type of the client secret. Use MANAGED if the secret is managed by the service, or EXTERNAL if you manage the secret yourself in Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecretSource")]
    public ClientSecretSourceVariantNfmcou? ClientSecretSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onBehalfOfTokenExchangeConfig")]
    public OnBehalfOfTokenExchangeConfigType? OnBehalfOfTokenExchangeConfig { get; init; }

    /// <summary>
    /// The client authentication method to use when authenticating with the token endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientAuthenticationMethod")]
    public ClientAuthenticationMethodCustomOauth2ProviderConfigInput? ClientAuthenticationMethod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateKeyJwtConfig")]
    public PrivateKeyJwtConfig? PrivateKeyJwtConfig { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateEndpoint")]
    public PrivateEndpoint? PrivateEndpoint { get; init; }

    /// <summary>
    /// The private endpoint overrides for the custom OAuth2 provider configuration.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomOauth2ProviderConfigInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OauthDiscovery.ValueEquals(other.OauthDiscovery)
            && ClientId.ValueEquals(other.ClientId)
            && ClientSecret.ValueEquals(other.ClientSecret)
            && ClientSecretConfig.ValueEquals(other.ClientSecretConfig)
            && ClientSecretSource.ValueEquals(other.ClientSecretSource)
            && OnBehalfOfTokenExchangeConfig.ValueEquals(other.OnBehalfOfTokenExchangeConfig)
            && ClientAuthenticationMethod.ValueEquals(other.ClientAuthenticationMethod)
            && PrivateKeyJwtConfig.ValueEquals(other.PrivateKeyJwtConfig)
            && PrivateEndpoint.ValueEquals(other.PrivateEndpoint)
            && PrivateEndpointOverrides.ValueEquals(other.PrivateEndpointOverrides)
            && CertificateConfigurations.ValueEquals(other.CertificateConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OauthDiscovery);
        hash.AddValue(ClientId);
        hash.AddValue(ClientSecret);
        hash.AddValue(ClientSecretConfig);
        hash.AddValue(ClientSecretSource);
        hash.AddValue(OnBehalfOfTokenExchangeConfig);
        hash.AddValue(ClientAuthenticationMethod);
        hash.AddValue(PrivateKeyJwtConfig);
        hash.AddValue(PrivateEndpoint);
        hash.AddValue(PrivateEndpointOverrides);
        hash.AddValue(CertificateConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
