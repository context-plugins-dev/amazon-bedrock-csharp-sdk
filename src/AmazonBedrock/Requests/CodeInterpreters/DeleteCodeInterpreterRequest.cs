namespace AmazonBedrock.Requests.CodeInterpreters;

/// <summary>
/// The inputs of the DeleteCodeInterpreter operation.
/// </summary>
public sealed record DeleteCodeInterpreterRequest
{
    /// <summary>
    /// The unique identifier of the code interpreter to delete.
    /// </summary>
    public required string CodeInterpreterId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
