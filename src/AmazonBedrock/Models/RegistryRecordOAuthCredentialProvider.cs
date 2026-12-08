using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RegistryRecordOAuthCredentialProvider
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the OAuth credential provider resource.
    /// </summary>
    [JsonPropertyName("providerArn")]
    public required string ProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth grant type. Currently only CLIENT_CREDENTIALS is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grantType")]
    public GrantTypeAmazonBedrockRecordsApi? GrantType { get; init; }

    /// <summary>
    /// The OAuth scopes to request during authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopes")]
    public IReadOnlyList<string>? Scopes { get; init; }

    /// <summary>
    /// Additional custom parameters for the OAuth flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customParameters")]
    public IReadOnlyDictionary<string, string>? CustomParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegistryRecordOAuthCredentialProvider? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProviderArn.ValueEquals(other.ProviderArn)
            && GrantType.ValueEquals(other.GrantType)
            && Scopes.ValueEquals(other.Scopes)
            && CustomParameters.ValueEquals(other.CustomParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProviderArn);
        hash.AddValue(GrantType);
        hash.AddValue(Scopes);
        hash.AddValue(CustomParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
