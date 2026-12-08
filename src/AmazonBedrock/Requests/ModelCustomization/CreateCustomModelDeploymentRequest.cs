using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ModelCustomization;

/// <summary>
/// The inputs of the CreateCustomModelDeployment operation.
/// </summary>
public sealed record CreateCustomModelDeploymentRequest
{
    public ModelCustomizationCustomModelDeploymentsRequest? Body { get; init; }
}
