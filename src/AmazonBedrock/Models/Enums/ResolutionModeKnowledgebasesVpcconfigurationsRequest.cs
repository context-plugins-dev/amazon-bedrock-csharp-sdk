using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Controls how a domain-name resourceTarget is resolved. This applies only when the target is a domain name; it has no effect for IP-address targets, which have no name to resolve. In all cases the resolved address must be reachable from inside your VPC. Valid values: IN_VPC (default, recommended) – The target domain name is resolved privately, using the DNS resolvers of the VPC, such as private Route 53 hosted zones or on-premises DNS reachable from the VPC. Use this for targets that are private to your VPC, such as internal load balancers, private hosted-zone names, or on-premises hosts. PUBLI
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolutionModeKnowledgebasesVpcconfigurationsRequest>))]
public sealed class ResolutionModeKnowledgebasesVpcconfigurationsRequest : OpenStringEnum<ResolutionModeKnowledgebasesVpcconfigurationsRequest>
{
    private ResolutionModeKnowledgebasesVpcconfigurationsRequest(string value) : base(value)
    {
    }

    public static readonly ResolutionModeKnowledgebasesVpcconfigurationsRequest Public = new("PUBLIC");

    public static readonly ResolutionModeKnowledgebasesVpcconfigurationsRequest InVpc = new("IN_VPC");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onInVpc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == InVpc => onInVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onInVpc, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == InVpc) onInVpc();
        else otherwise(Value);
    }
}
