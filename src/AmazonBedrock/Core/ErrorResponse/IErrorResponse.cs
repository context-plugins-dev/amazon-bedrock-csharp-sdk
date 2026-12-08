using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
