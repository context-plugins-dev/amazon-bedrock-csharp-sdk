namespace AmazonBedrock.Requests.Recommendations;

/// <summary>
/// The inputs of the DeleteRecommendation operation.
/// </summary>
public sealed record DeleteRecommendationRequest
{
    /// <summary>
    /// The unique identifier of the recommendation to delete.
    /// </summary>
    public required string RecommendationId { get; init; }
}
