using System.Net.Http;

namespace AmazonBedrock.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
