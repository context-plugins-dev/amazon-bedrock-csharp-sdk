using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.InferenceProfiles;

/// <summary>
/// The inputs of the CreateInferenceProfile operation.
/// </summary>
public sealed record CreateInferenceProfileRequest
{
    public InferenceProfilesRequest? Body { get; init; }
}
