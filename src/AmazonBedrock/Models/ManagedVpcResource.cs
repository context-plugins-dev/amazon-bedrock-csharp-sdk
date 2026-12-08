using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ManagedVpcResource
{
    /// <summary>
    /// The ID of the VPC that contains your private resource.
    /// </summary>
    [JsonPropertyName("vpcIdentifier")]
    public required string VpcIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subnet IDs within the VPC where the VPC Lattice resource gateway is placed.
    /// </summary>
    [JsonPropertyName("subnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP address type for the resource configuration endpoint.
    /// </summary>
    [JsonPropertyName("endpointIpAddressType")]
    public required EndpointIpAddressType EndpointIpAddressType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The security group IDs to associate with the VPC Lattice resource gateway. If not specified, the default security group for the VPC is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// Tags to apply to the managed VPC Lattice resource gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An intermediate domain to use as the resource configuration endpoint instead of the actual target domain. Use this when you want to route traffic through an intermediate component such as a VPC endpoint or internal load balancer. For more information, see xref:lattice-vpc-egress-routing-domain[Route traffic through an intermediate domain].
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("routingDomain")]
    public string? RoutingDomain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedVpcResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcIdentifier.ValueEquals(other.VpcIdentifier)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && EndpointIpAddressType.ValueEquals(other.EndpointIpAddressType)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && Tags.ValueEquals(other.Tags)
            && RoutingDomain.ValueEquals(other.RoutingDomain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcIdentifier);
        hash.AddValue(SubnetIds);
        hash.AddValue(EndpointIpAddressType);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(Tags);
        hash.AddValue(RoutingDomain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
