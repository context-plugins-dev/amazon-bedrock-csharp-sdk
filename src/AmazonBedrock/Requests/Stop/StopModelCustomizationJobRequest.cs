namespace AmazonBedrock.Requests.Stop;

/// <summary>
/// The inputs of the StopModelCustomizationJob operation.
/// </summary>
public sealed record StopModelCustomizationJobRequest
{
    /// <summary>
    /// Job identifier of the job to stop.
    /// </summary>
    public required string JobIdentifier { get; init; }
}
