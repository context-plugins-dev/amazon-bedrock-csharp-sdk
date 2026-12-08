using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the TagResourceAmazonBedrockOperationsApi operation.
/// </summary>
public sealed record TagResourceAmazonBedrockOperationsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource to tag.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
