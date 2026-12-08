using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record IdentitiesOauth2TokenRequest
{
    /// <summary>
    /// The identity token of the workload from which you want to retrieve the OAuth2 token.
    /// </summary>
    [JsonPropertyName("workloadIdentityToken")]
    public required string WorkloadIdentityToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the resource's credential provider.
    /// </summary>
    [JsonPropertyName("resourceCredentialProviderName")]
    public required string ResourceCredentialProviderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth scopes being requested.
    /// </summary>
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<string> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of flow to be performed.
    /// </summary>
    [JsonPropertyName("oauth2Flow")]
    public required Oauth2Flow Oauth2Flow
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the user's authentication session for retrieving OAuth2 tokens. This ID tracks the authorization flow state across multiple requests and responses during the OAuth2 authentication process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionUri")]
    public string? SessionUri { get; init; }

    /// <summary>
    /// The callback URL to redirect to after the OAuth 2.0 token retrieval is complete. This URL must be one of the provided URLs configured for the workload identity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceOauth2ReturnUrl")]
    public string? ResourceOauth2ReturnUrl { get; init; }

    /// <summary>
    /// Indicates whether to always initiate a new three-legged OAuth (3LO) flow, regardless of any existing session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forceAuthentication")]
    public bool? ForceAuthentication { get; init; }

    /// <summary>
    /// A map of custom parameters to include in the authorization request to the resource credential provider. These parameters are in addition to the standard OAuth 2.0 flow parameters, and will not override them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customParameters")]
    public IReadOnlyDictionary<string, string>? CustomParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An opaque string that will be sent back to the callback URL provided in resourceOauth2ReturnUrl. This state should be used to protect the callback URL of your application against CSRF attacks by ensuring the response corresponds to the original request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customState")]
    public string? CustomState { get; init; }

    /// <summary>
    /// The resources to include in the token request. These are used to specify the target resources for which the OAuth2 token is being requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resources")]
    public IReadOnlyList<string>? Resources { get; init; }

    /// <summary>
    /// The audiences to include in the token request. These are used to specify the intended recipients of the OAuth2 token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audiences")]
    public IReadOnlyList<string>? Audiences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdentitiesOauth2TokenRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkloadIdentityToken.ValueEquals(other.WorkloadIdentityToken)
            && ResourceCredentialProviderName.ValueEquals(other.ResourceCredentialProviderName)
            && Scopes.ValueEquals(other.Scopes)
            && Oauth2Flow.ValueEquals(other.Oauth2Flow)
            && SessionUri.ValueEquals(other.SessionUri)
            && ResourceOauth2ReturnUrl.ValueEquals(other.ResourceOauth2ReturnUrl)
            && ForceAuthentication.ValueEquals(other.ForceAuthentication)
            && CustomParameters.ValueEquals(other.CustomParameters)
            && CustomState.ValueEquals(other.CustomState)
            && Resources.ValueEquals(other.Resources)
            && Audiences.ValueEquals(other.Audiences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkloadIdentityToken);
        hash.AddValue(ResourceCredentialProviderName);
        hash.AddValue(Scopes);
        hash.AddValue(Oauth2Flow);
        hash.AddValue(SessionUri);
        hash.AddValue(ResourceOauth2ReturnUrl);
        hash.AddValue(ForceAuthentication);
        hash.AddValue(CustomParameters);
        hash.AddValue(CustomState);
        hash.AddValue(Resources);
        hash.AddValue(Audiences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
