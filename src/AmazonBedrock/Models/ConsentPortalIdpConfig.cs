using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConsentPortalIdpConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the OAuth2 credential provider used to authenticate end users to the consent portal.
    /// </summary>
    [JsonPropertyName("credentialProviderArn")]
    public required string CredentialProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth2 scopes that the consent portal requests when authenticating end users.
    /// </summary>
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<string> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The audience value that the consent portal includes when requesting tokens from the identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audience")]
    public string? Audience { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConsentPortalIdpConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CredentialProviderArn.ValueEquals(other.CredentialProviderArn)
            && Scopes.ValueEquals(other.Scopes)
            && Audience.ValueEquals(other.Audience)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CredentialProviderArn);
        hash.AddValue(Scopes);
        hash.AddValue(Audience);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
