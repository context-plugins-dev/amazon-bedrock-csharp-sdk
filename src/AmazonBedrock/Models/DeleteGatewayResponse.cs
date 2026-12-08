using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteGatewayResponse
{
    /// <summary>
    /// The unique identifier of the deleted gateway.
    /// </summary>
    [JsonPropertyName("gatewayId")]
    public required string GatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the gateway deletion.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteGatewayResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reasons for the current status of the gateway deletion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReasons")]
    public IReadOnlyList<string>? StatusReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteGatewayResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GatewayId.ValueEquals(other.GatewayId)
            && Status.ValueEquals(other.Status)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GatewayId);
        hash.AddValue(Status);
        hash.AddValue(StatusReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
