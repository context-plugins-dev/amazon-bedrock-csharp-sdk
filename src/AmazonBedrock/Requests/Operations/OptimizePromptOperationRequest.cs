using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the OptimizePrompt operation.
/// </summary>
public sealed record OptimizePromptOperationRequest
{
    public OptimizePromptRequest? Body { get; init; }
}
