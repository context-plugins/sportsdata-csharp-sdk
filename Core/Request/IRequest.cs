using System.Net.Http;

namespace SportsData.Core.Request;

internal interface IRequest
{
    HttpContent Get();

    bool CanRetry { get; }
}