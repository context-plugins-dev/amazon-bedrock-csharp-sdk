namespace AmazonBedrock.Requests.CodeInterpreters;

/// <summary>
/// The inputs of the GetCodeInterpreter operation.
/// </summary>
public sealed record GetCodeInterpreterRequest
{
    /// <summary>
    /// The unique identifier of the code interpreter to retrieve.
    /// </summary>
    public required string CodeInterpreterId { get; init; }
}
