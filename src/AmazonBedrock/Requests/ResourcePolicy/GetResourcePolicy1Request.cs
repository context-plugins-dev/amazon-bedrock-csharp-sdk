namespace AmazonBedrock.Requests.ResourcePolicy;

/// <summary>
/// The inputs of the GetResourcePolicy1 operation.
/// </summary>
public sealed record GetResourcePolicy1Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the knowledge base to retrieve the resource policy for.
    /// </summary>
    public required string ResourceArn { get; init; }
}
