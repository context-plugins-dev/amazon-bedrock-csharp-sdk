using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record SharePointSourceConfiguration
{
    /// <summary>
    /// The identifier of your Microsoft 365 tenant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tenantId")]
    public string? TenantId { get; init; }

    /// <summary>
    /// The domain of your SharePoint instance or site URL/URLs.
    /// </summary>
    [JsonPropertyName("domain")]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of one or more SharePoint site URLs.
    /// </summary>
    [JsonPropertyName("siteUrls")]
    public required IReadOnlyList<string> SiteUrls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The supported host type, whether online/cloud or server/on-premises.
    /// </summary>
    [JsonPropertyName("hostType")]
    public string HostType { get; } = "ONLINE";

    /// <summary>
    /// The supported authentication type to authenticate and connect to your SharePoint site/sites.
    /// </summary>
    [JsonPropertyName("authType")]
    public required AuthTypeSharePointSourceConfiguration AuthType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name of an Secrets Manager secret that stores your authentication credentials for your SharePoint site/sites. For more information on the key-value pairs that must be included in your secret, depending on your authentication type, see SharePoint connection configuration.
    /// </summary>
    [JsonPropertyName("credentialsSecretArn")]
    public required string CredentialsSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SharePointSourceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TenantId.ValueEquals(other.TenantId)
            && Domain.ValueEquals(other.Domain)
            && SiteUrls.ValueEquals(other.SiteUrls)
            && HostType.ValueEquals(other.HostType)
            && AuthType.ValueEquals(other.AuthType)
            && CredentialsSecretArn.ValueEquals(other.CredentialsSecretArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TenantId);
        hash.AddValue(Domain);
        hash.AddValue(SiteUrls);
        hash.AddValue(HostType);
        hash.AddValue(AuthType);
        hash.AddValue(CredentialsSecretArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
