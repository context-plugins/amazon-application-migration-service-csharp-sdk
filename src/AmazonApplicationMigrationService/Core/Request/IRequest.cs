using System.Net.Http;

namespace AmazonApplicationMigrationService.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
