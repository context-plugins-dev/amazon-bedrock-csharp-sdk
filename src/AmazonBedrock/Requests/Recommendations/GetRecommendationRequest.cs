namespace AmazonBedrock.Requests.Recommendations;

/// <summary>
/// The inputs of the GetRecommendation operation.
/// </summary>
public sealed record GetRecommendationRequest
{
    /// <summary>
    /// The unique identifier of the recommendation to retrieve.
    /// </summary>
    public required string RecommendationId { get; init; }
}
