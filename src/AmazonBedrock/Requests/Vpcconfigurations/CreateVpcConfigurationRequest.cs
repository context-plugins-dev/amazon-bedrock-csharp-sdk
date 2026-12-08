using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Vpcconfigurations;

/// <summary>
/// The inputs of the CreateVpcConfiguration operation.
/// </summary>
public sealed record CreateVpcConfigurationRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base to associate this VPC configuration with.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    public KnowledgebasesVpcconfigurationsRequest? Body { get; init; }
}
