using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeWebSearch operation.
/// </summary>
public sealed record InvokeWebSearchRequest
{
    /// <summary>
    /// The identifier of the web search tool to invoke. The Amazon Web Services-managed web search tool is web-search.v1.
    /// </summary>
    public required string WebSearchId { get; init; }

    public WebSearchInvokeRequest? Body { get; init; }
}
