using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Prompts;

/// <summary>
/// The inputs of the CreatePrompt operation.
/// </summary>
public sealed record CreatePromptRequest
{
    public PromptsRequest? Body { get; init; }
}
