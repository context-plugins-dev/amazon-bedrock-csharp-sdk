using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteGatewayTargetResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway.
    /// </summary>
    [JsonPropertyName("gatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the deleted gateway target.
    /// </summary>
    [JsonPropertyName("targetId")]
    public required string TargetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the gateway target deletion.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteGatewayTargetResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reasons for the current status of the gateway target deletion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReasons")]
    public IReadOnlyList<string>? StatusReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteGatewayTargetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GatewayArn.ValueEquals(other.GatewayArn)
            && TargetId.ValueEquals(other.TargetId)
            && Status.ValueEquals(other.Status)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GatewayArn);
        hash.AddValue(TargetId);
        hash.AddValue(Status);
        hash.AddValue(StatusReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
