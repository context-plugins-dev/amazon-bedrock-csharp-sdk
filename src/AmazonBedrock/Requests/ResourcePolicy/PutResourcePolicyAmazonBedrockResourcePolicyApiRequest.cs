using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the PutResourcePolicyAmazonBedrockResourcePolicyApi operation.
/// </summary>
public sealed record PutResourcePolicyAmazonBedrockResourcePolicyApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the knowledge base to attach the resource policy to.
    /// </summary>
    public required string ResourceArn { get; init; }

    public ResourcepolicyRequestPutResourcePolicy? Body { get; init; }
}
