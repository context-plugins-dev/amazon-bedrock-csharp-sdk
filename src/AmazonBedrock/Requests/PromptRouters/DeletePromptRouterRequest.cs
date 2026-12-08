namespace AmazonBedrock.Requests.PromptRouters;

/// <summary>
/// The inputs of the DeletePromptRouter operation.
/// </summary>
public sealed record DeletePromptRouterRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the prompt router to delete.
    /// </summary>
    public required string PromptRouterArn { get; init; }
}
