using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PaymentsManagersConnectorsRequest
{
    /// <summary>
    /// The name of the payment connector.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the payment connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of payment connector, which determines the payment provider integration.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypePaymentsManagersConnectorsRequest Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The credential provider configurations for the payment connector. These configurations specify how the connector authenticates with the payment provider.
    /// </summary>
    [JsonPropertyName("credentialProviderConfigurations")]
    public required IReadOnlyList<CredentialsProviderConfiguration> CredentialProviderConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provision mode for creating the payment connector. If you don't specify a value, the default is MANUAL. MANUAL - You provide the credential provider configurations directly. QUICK_CREATE - The service orchestrates OAuth consent and provisions the credential provider for you.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisionMode")]
    public ProvisionModePaymentsManagersConnectorsRequest? ProvisionMode { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentsManagersConnectorsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && CredentialProviderConfigurations.ValueEquals(other.CredentialProviderConfigurations)
            && ProvisionMode.ValueEquals(other.ProvisionMode)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(CredentialProviderConfigurations);
        hash.AddValue(ProvisionMode);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
