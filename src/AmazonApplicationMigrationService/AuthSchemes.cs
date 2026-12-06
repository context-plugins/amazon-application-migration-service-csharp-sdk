using AmazonApplicationMigrationService.Core;
using AmazonApplicationMigrationService.Core.Authentication;
using AmazonApplicationMigrationService.Core.Authentication.ApiKey;

namespace AmazonApplicationMigrationService;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonApplicationMigrationServiceClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_APPLICATION_MIGRATION_SERVICE_SIGV4"));
    }
}
