using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AllowedWorkloadConfiguration
{
    /// <summary>
    /// The list of hosting environments whose workloads are allowed to invoke the target. At launch, the only supported hosting environment is AgentCore Gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostingEnvironments")]
    public IReadOnlyList<HostingEnvironment>? HostingEnvironments { get; init; }

    /// <summary>
    /// The list of workload identities that are allowed to invoke the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadIdentities")]
    public IReadOnlyList<string>? WorkloadIdentities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AllowedWorkloadConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HostingEnvironments.ValueEquals(other.HostingEnvironments)
            && WorkloadIdentities.ValueEquals(other.WorkloadIdentities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HostingEnvironments);
        hash.AddValue(WorkloadIdentities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
