using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record OAuthCredentialProvider
{
    /// <summary>
    /// The ARN of the OAuth 2.0 credential provider in AgentCore Identity.
    /// </summary>
    [JsonPropertyName("providerArn")]
    public required string ProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth 2.0 scopes to request when obtaining an access token.
    /// </summary>
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<string> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional custom parameters to include in the OAuth 2.0 token request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customParameters")]
    public IReadOnlyDictionary<string, string>? CustomParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The OAuth 2.0 grant type to use for authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grantType")]
    public GrantType? GrantType { get; init; }

    /// <summary>
    /// The default return URL for the OAuth 2.0 authorization flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultReturnUrl")]
    public string? DefaultReturnUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OAuthCredentialProvider? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProviderArn.ValueEquals(other.ProviderArn)
            && Scopes.ValueEquals(other.Scopes)
            && CustomParameters.ValueEquals(other.CustomParameters)
            && GrantType.ValueEquals(other.GrantType)
            && DefaultReturnUrl.ValueEquals(other.DefaultReturnUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProviderArn);
        hash.AddValue(Scopes);
        hash.AddValue(CustomParameters);
        hash.AddValue(GrantType);
        hash.AddValue(DefaultReturnUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
