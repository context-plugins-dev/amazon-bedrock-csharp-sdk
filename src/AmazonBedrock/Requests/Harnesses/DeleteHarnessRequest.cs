namespace AmazonBedrock.Requests.Harnesses;

/// <summary>
/// The inputs of the DeleteHarness operation.
/// </summary>
public sealed record DeleteHarnessRequest
{
    /// <summary>
    /// The ID of the harness to delete.
    /// </summary>
    public required string HarnessId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }

    /// <summary>
    /// Whether to delete the managed memory on harness deletion. Default: true. If false, the memory is disassociated and becomes a regular customer-owned resource.
    /// </summary>
    public bool? DeleteManagedMemory { get; init; }
}
