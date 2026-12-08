namespace AmazonBedrock.Requests.ModelCustomization;

/// <summary>
/// The inputs of the GetModelCustomizationJob operation.
/// </summary>
public sealed record GetModelCustomizationJobRequest
{
    /// <summary>
    /// Identifier for the customization job.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
