namespace AmazonBedrock.Requests.Vpcconfigurations;

/// <summary>
/// The inputs of the GetVpcConfiguration operation.
/// </summary>
public sealed record GetVpcConfigurationRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base that owns the VPC configuration.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the VPC configuration to retrieve.
    /// </summary>
    public required string VpcConfigurationId { get; init; }
}
