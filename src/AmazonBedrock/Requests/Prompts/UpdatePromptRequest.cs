using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Prompts;

/// <summary>
/// The inputs of the UpdatePrompt operation.
/// </summary>
public sealed record UpdatePromptRequest
{
    /// <summary>
    /// The unique identifier of the prompt.
    /// </summary>
    public required string PromptIdentifier { get; init; }

    public PromptsRequestUpdatePrompt? Body { get; init; }
}
