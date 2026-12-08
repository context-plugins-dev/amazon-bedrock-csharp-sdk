using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentcoreControlVpcConfig
{
    /// <summary>
    /// The security groups associated with the VPC configuration.
    /// </summary>
    [JsonPropertyName("securityGroups")]
    public required IReadOnlyList<string> SecurityGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subnets associated with the VPC configuration.
    /// </summary>
    [JsonPropertyName("subnets")]
    public required IReadOnlyList<string> Subnets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This field applies only to Agent Runtimes. It is not applicable to Browsers or Code Interpreters. Controls whether a service-managed Amazon S3 gateway endpoint is provisioned in the VPC network topology for the agent runtime. This gateway is used by Amazon Bedrock AgentCore Runtime to download code and container images during agent startup. Starting May 5, 2026, Amazon Bedrock AgentCore Runtime is gradually rolling out a change to how network isolation is configured for VPC mode agents. Agent runtimes created on or after this rollout will no longer include the service-managed Amazon S3 gateway
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireServiceS3Endpoint")]
    public bool? RequireServiceS3Endpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentcoreControlVpcConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityGroups.ValueEquals(other.SecurityGroups)
            && Subnets.ValueEquals(other.Subnets)
            && RequireServiceS3Endpoint.ValueEquals(other.RequireServiceS3Endpoint)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityGroups);
        hash.AddValue(Subnets);
        hash.AddValue(RequireServiceS3Endpoint);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
