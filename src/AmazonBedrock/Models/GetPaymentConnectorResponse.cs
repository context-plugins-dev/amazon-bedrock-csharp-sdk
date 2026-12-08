using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetPaymentConnectorResponse
{
    /// <summary>
    /// The unique identifier of the payment connector.
    /// </summary>
    [JsonPropertyName("paymentConnectorId")]
    public required string PaymentConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The description of the payment connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of the payment connector, which determines the payment provider integration.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeGetPaymentConnectorResponse Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies how the payment connector was provisioned. Payment connectors that were created before this field was available return MANUAL. MANUAL - You provided the credential provider configurations, so you own the credentials. Rotate them with the payment provider, then call UpdatePaymentCredentialProvider. QUICK_CREATE - AgentCore provisioned the credential provider for you, so the credentials are service-managed. You can rotate them with RotatePaymentConnectorCredentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisionMode")]
    public ProvisionMode? ProvisionMode { get; init; }

    /// <summary>
    /// The credential provider configurations for the payment connector.
    /// </summary>
    [JsonPropertyName("credentialProviderConfigurations")]
    public required IReadOnlyList<CredentialsProviderConfiguration> CredentialProviderConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the payment connector was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the payment connector was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    /// <summary>
    /// The current status of the payment connector. Possible values include CREATING, READY, UPDATING, DELETING, CREATE_FAILED, UPDATE_FAILED, and DELETE_FAILED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockConnectorsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL that the user must open to complete OAuth consent. This field is only present when the payment connector status is PENDING_AUTHENTICATION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationUrl")]
    public string? AuthorizationUrl { get; init; }

    /// <summary>
    /// The timestamp when the payment connector's current service-managed credentials took effect. It is first set when the credentials are provisioned and is updated by each rotation. This field is present only for payment connectors with a provisionMode of QUICK_CREATE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialsUpdatedAt")]
    public DateTimeOffset? CredentialsUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPaymentConnectorResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaymentConnectorId.ValueEquals(other.PaymentConnectorId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Type.ValueEquals(other.Type)
            && ProvisionMode.ValueEquals(other.ProvisionMode)
            && CredentialProviderConfigurations.ValueEquals(other.CredentialProviderConfigurations)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Status.ValueEquals(other.Status)
            && AuthorizationUrl.ValueEquals(other.AuthorizationUrl)
            && CredentialsUpdatedAt.ValueEquals(other.CredentialsUpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaymentConnectorId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Type);
        hash.AddValue(ProvisionMode);
        hash.AddValue(CredentialProviderConfigurations);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Status);
        hash.AddValue(AuthorizationUrl);
        hash.AddValue(CredentialsUpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
