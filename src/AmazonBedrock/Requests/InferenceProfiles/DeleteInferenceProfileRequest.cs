namespace AmazonBedrock.Requests.InferenceProfiles;

/// <summary>
/// The inputs of the DeleteInferenceProfile operation.
/// </summary>
public sealed record DeleteInferenceProfileRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or ID of the application inference profile to delete.
    /// </summary>
    public required string InferenceProfileIdentifier { get; init; }
}
