using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Browsers;

/// <summary>
/// The inputs of the CreateBrowser operation.
/// </summary>
public sealed record CreateBrowserRequest
{
    public BrowsersRequest? Body { get; init; }
}
