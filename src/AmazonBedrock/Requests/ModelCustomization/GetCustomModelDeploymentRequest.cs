namespace AmazonBedrock.Requests.ModelCustomization;

/// <summary>
/// The inputs of the GetCustomModelDeployment operation.
/// </summary>
public sealed record GetCustomModelDeploymentRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or name of the custom model deployment to retrieve information about.
    /// </summary>
    public required string CustomModelDeploymentIdentifier { get; init; }
}
