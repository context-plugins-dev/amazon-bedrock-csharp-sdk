namespace AmazonBedrock.Requests.ModelCustomization;

/// <summary>
/// The inputs of the DeleteCustomModelDeployment operation.
/// </summary>
public sealed record DeleteCustomModelDeploymentRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or name of the custom model deployment to delete.
    /// </summary>
    public required string CustomModelDeploymentIdentifier { get; init; }
}
