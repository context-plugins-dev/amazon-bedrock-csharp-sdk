using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListTagsForResourceAmazonBedrockOperationsApiPost operation.
/// </summary>
public sealed record ListTagsForResourceAmazonBedrockOperationsApiPostRequest
{
    public required XAmzTargetListTagsForResource XAmzTarget { get; init; }
}
