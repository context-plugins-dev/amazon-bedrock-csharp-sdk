using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the CreatePromptVersion operation.
/// </summary>
public sealed record CreatePromptVersionRequest
{
    /// <summary>
    /// The unique identifier of the prompt that you want to create a version of.
    /// </summary>
    public required string PromptIdentifier { get; init; }

    public PromptsVersionsRequest? Body { get; init; }
}
