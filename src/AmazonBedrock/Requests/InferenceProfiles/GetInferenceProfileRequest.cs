namespace AmazonBedrock.Requests.InferenceProfiles;

/// <summary>
/// The inputs of the GetInferenceProfile operation.
/// </summary>
public sealed record GetInferenceProfileRequest
{
    /// <summary>
    /// The ID or Amazon Resource Name (ARN) of the inference profile.
    /// </summary>
    public required string InferenceProfileIdentifier { get; init; }
}
