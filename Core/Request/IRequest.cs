using System.Net.Http;

namespace Sportsdata.Core.Request;

internal interface IRequest
{
    HttpContent Get();

    bool CanRetry { get; }
}