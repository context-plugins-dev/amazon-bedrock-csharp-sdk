using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.CodeInterpreters;

/// <summary>
/// The inputs of the CreateCodeInterpreter operation.
/// </summary>
public sealed record CreateCodeInterpreterRequest
{
    public CodeInterpretersRequest? Body { get; init; }
}
