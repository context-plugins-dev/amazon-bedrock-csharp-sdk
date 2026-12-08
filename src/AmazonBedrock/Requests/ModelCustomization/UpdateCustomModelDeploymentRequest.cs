using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ModelCustomization;

/// <summary>
/// The inputs of the UpdateCustomModelDeployment operation.
/// </summary>
public sealed record UpdateCustomModelDeploymentRequest
{
    /// <summary>
    /// Identifier of the custom model deployment to update with the new custom model.
    /// </summary>
    public required string CustomModelDeploymentIdentifier { get; init; }

    public ModelCustomizationCustomModelDeploymentsRequestUpdateCustomModelDeployment? Body { get; init; }
}
