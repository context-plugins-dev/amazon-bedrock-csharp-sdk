using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record EmbeddedCryptoWallet
{
    /// <summary>
    /// The blockchain network for this embedded crypto wallet. Supported networks: ETHEREUM, SOLANA.
    /// </summary>
    [JsonPropertyName("network")]
    public required Network Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of linked accounts linked to this wallet. Each represents a way the end user can authenticate to this wallet.
    /// </summary>
    [JsonPropertyName("linkedAccounts")]
    public required IReadOnlyList<LinkedAccount> LinkedAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The wallet address on the specified blockchain network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("walletAddress")]
    public string? WalletAddress { get; init; }

    /// <summary>
    /// URL for the end user to complete a provider-specific action such as wallet linking or onboarding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectUrl")]
    public string? RedirectUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EmbeddedCryptoWallet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Network.ValueEquals(other.Network)
            && LinkedAccounts.ValueEquals(other.LinkedAccounts)
            && WalletAddress.ValueEquals(other.WalletAddress)
            && RedirectUrl.ValueEquals(other.RedirectUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Network);
        hash.AddValue(LinkedAccounts);
        hash.AddValue(WalletAddress);
        hash.AddValue(RedirectUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
