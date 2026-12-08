namespace AmazonBedrock.Requests.AbTests;

/// <summary>
/// The inputs of the GetAbTest operation.
/// </summary>
public sealed record GetAbTestRequest
{
    /// <summary>
    /// The unique identifier of the A/B test to retrieve.
    /// </summary>
    public required string AbTestId { get; init; }
}
