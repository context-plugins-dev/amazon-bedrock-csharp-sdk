namespace AmazonBedrock.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyRequest
{
    /// <summary>
    /// The ARN of the Bedrock resource to which this resource policy applies.
    /// </summary>
    public required string ResourceArn { get; init; }
}
