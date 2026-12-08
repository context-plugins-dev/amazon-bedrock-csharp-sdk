using System.Collections.Generic;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the UntagResourceAmazonBedrockOperationsApi operation.
/// </summary>
public sealed record UntagResourceAmazonBedrockOperationsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource from which to remove tags.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// A list of keys of the tags to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
