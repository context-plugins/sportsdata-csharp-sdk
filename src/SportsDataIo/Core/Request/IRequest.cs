using System.Net.Http;

namespace SportsDataIo.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
