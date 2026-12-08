namespace AmazonBedrock.Requests.AbTests;

/// <summary>
/// The inputs of the DeleteAbTest operation.
/// </summary>
public sealed record DeleteAbTestRequest
{
    /// <summary>
    /// The unique identifier of the A/B test to delete.
    /// </summary>
    public required string AbTestId { get; init; }
}
