namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the DeleteMemory operation.
/// </summary>
public sealed record DeleteMemoryRequest
{
    /// <summary>
    /// The unique identifier of the memory to delete.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// A client token is used for keeping track of idempotent requests. It can contain a session id which can be around 250 chars, combined with a unique Amazon Web Services identifier.
    /// </summary>
    public string? ClientToken { get; init; }
}
