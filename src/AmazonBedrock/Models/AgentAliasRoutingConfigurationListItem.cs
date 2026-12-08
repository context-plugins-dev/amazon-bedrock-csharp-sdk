using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AgentAliasRoutingConfigurationListItem
{
    /// <summary>
    /// The version of the agent with which the alias is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentVersion")]
    public string? AgentVersion { get; init; }

    /// <summary>
    /// Information on the Provisioned Throughput assigned to an agent alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisionedThroughput")]
    public string? ProvisionedThroughput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
