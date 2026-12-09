using System.Threading;
using System.Threading.Tasks;
using Alphaai.Core.Models;

namespace Alphaai.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
