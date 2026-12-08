namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListTagsForResourceAmazonBedrockOperationsApi operation.
/// </summary>
public sealed record ListTagsForResourceAmazonBedrockOperationsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource for which to list tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
