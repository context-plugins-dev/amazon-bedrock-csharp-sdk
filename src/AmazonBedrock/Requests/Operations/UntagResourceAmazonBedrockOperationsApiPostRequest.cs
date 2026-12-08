using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the UntagResourceAmazonBedrockOperationsApiPost operation.
/// </summary>
public sealed record UntagResourceAmazonBedrockOperationsApiPostRequest
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
