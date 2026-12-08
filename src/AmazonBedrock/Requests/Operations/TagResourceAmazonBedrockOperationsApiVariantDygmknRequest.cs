using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the TagResourceAmazonBedrockOperationsApiVariantDygmkn operation.
/// </summary>
public sealed record TagResourceAmazonBedrockOperationsApiVariantDygmknRequest
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
