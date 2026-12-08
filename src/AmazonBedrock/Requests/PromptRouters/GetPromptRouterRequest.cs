namespace AmazonBedrock.Requests.PromptRouters;

/// <summary>
/// The inputs of the GetPromptRouter operation.
/// </summary>
public sealed record GetPromptRouterRequest
{
    /// <summary>
    /// The prompt router's ARN
    /// </summary>
    public required string PromptRouterArn { get; init; }
}
