using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Oauth2AuthorizationServerMetadata
{
    /// <summary>
    /// The issuer URL for the OAuth2 authorization server.
    /// </summary>
    [JsonPropertyName("issuer")]
    public required string Issuer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authorization endpoint URL for the OAuth2 authorization server.
    /// </summary>
    [JsonPropertyName("authorizationEndpoint")]
    public required string AuthorizationEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token endpoint URL for the OAuth2 authorization server.
    /// </summary>
    [JsonPropertyName("tokenEndpoint")]
    public required string TokenEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The supported response types for the OAuth2 authorization server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseTypes")]
    public IReadOnlyList<string>? ResponseTypes { get; init; }

    /// <summary>
    /// The authentication methods supported by the token endpoint. This specifies how clients can authenticate when requesting tokens from the authorization server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenEndpointAuthMethods")]
    public IReadOnlyList<string>? TokenEndpointAuthMethods { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Oauth2AuthorizationServerMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Issuer.ValueEquals(other.Issuer)
            && AuthorizationEndpoint.ValueEquals(other.AuthorizationEndpoint)
            && TokenEndpoint.ValueEquals(other.TokenEndpoint)
            && ResponseTypes.ValueEquals(other.ResponseTypes)
            && TokenEndpointAuthMethods.ValueEquals(other.TokenEndpointAuthMethods)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Issuer);
        hash.AddValue(AuthorizationEndpoint);
        hash.AddValue(TokenEndpoint);
        hash.AddValue(ResponseTypes);
        hash.AddValue(TokenEndpointAuthMethods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
