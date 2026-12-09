using System.Net.Http;

namespace Alphaai.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
