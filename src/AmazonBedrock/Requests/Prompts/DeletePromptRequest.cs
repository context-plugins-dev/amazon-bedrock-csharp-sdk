namespace AmazonBedrock.Requests.Prompts;

/// <summary>
/// The inputs of the DeletePrompt operation.
/// </summary>
public sealed record DeletePromptRequest
{
    /// <summary>
    /// The unique identifier of the prompt.
    /// </summary>
    public required string PromptIdentifier { get; init; }

    /// <summary>
    /// The version of the prompt to delete. To delete the prompt, omit this field.
    /// </summary>
    public string? PromptVersion { get; init; }
}
