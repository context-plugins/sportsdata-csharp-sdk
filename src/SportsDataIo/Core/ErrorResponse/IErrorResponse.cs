using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
