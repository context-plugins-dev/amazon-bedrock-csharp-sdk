using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.PromptRouters;

/// <summary>
/// The inputs of the CreatePromptRouter operation.
/// </summary>
public sealed record CreatePromptRouterRequest
{
    public PromptRoutersRequest? Body { get; init; }
}
