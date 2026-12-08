using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ModelCustomization;

/// <summary>
/// The inputs of the CreateModelCustomizationJob operation.
/// </summary>
public sealed record CreateModelCustomizationJobRequest
{
    public ModelCustomizationJobsRequest? Body { get; init; }
}
