using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Recommendations;

/// <summary>
/// The inputs of the StartRecommendation operation.
/// </summary>
public sealed record StartRecommendationRequest
{
    public RecommendationsRequest? Body { get; init; }
}
