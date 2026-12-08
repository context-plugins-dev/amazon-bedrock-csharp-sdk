namespace AmazonBedrock.Requests.Vpcconfigurations;

/// <summary>
/// The inputs of the DeleteVpcConfiguration operation.
/// </summary>
public sealed record DeleteVpcConfigurationRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base that owns the VPC configuration.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    /// <summary>
    /// The unique identifier of the VPC configuration to delete.
    /// </summary>
    public required string VpcConfigurationId { get; init; }
}
