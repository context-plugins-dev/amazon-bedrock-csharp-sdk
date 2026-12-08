namespace AmazonBedrock.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the DeleteResourcePolicyAmazonBedrockResourcePolicyApi operation.
/// </summary>
public sealed record DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the knowledge base to remove the resource policy from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The expected revision identifier of the resource policy. Use this to prevent conflicts when multiple users update the same policy concurrently.
    /// </summary>
    public string? ExpectedRevisionId { get; init; }
}
