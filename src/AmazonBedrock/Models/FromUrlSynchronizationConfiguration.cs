using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FromUrlSynchronizationConfiguration
{
    /// <summary>
    /// The HTTPS URL of the MCP server to synchronize from.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional list of credential provider configurations for authenticating with the MCP server. At most one credential provider configuration can be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialProviderConfigurations")]
    public IReadOnlyList<RegistryRecordCredentialProviderConfiguration>? CredentialProviderConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FromUrlSynchronizationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && CredentialProviderConfigurations.ValueEquals(other.CredentialProviderConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(CredentialProviderConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
