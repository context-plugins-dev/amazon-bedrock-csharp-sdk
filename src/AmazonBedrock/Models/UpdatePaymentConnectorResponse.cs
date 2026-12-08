using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdatePaymentConnectorResponse
{
    /// <summary>
    /// The unique identifier of the updated payment connector.
    /// </summary>
    [JsonPropertyName("paymentConnectorId")]
    public required string PaymentConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the parent payment manager.
    /// </summary>
    [JsonPropertyName("paymentManagerId")]
    public required string PaymentManagerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the updated payment connector.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the updated payment connector.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeUpdatePaymentConnectorResponse Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The credential provider configurations for the updated payment connector.
    /// </summary>
    [JsonPropertyName("credentialProviderConfigurations")]
    public required IReadOnlyList<CredentialsProviderConfiguration> CredentialProviderConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the payment connector was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    /// <summary>
    /// The current status of the updated payment connector. Possible values include CREATING, READY, UPDATING, DELETING, CREATE_FAILED, UPDATE_FAILED, and DELETE_FAILED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdatePaymentConnectorResponse Status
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdatePaymentConnectorResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PaymentConnectorId.ValueEquals(other.PaymentConnectorId)
            && PaymentManagerId.ValueEquals(other.PaymentManagerId)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && CredentialProviderConfigurations.ValueEquals(other.CredentialProviderConfigurations)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Status.ValueEquals(other.Status)
            && AuthorizationUrl.ValueEquals(other.AuthorizationUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PaymentConnectorId);
        hash.AddValue(PaymentManagerId);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(CredentialProviderConfigurations);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Status);
        hash.AddValue(AuthorizationUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
