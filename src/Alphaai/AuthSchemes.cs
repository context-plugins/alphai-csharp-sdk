using Alphaai.Core;
using Alphaai.Core.Authentication;
using Alphaai.Core.Authentication.Bearer;

namespace Alphaai;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKey { get; }

    public AuthSchemes(AlphaaiClientOptions options)
    {
        ApiKey =
            BearerAuthScheme.Create(
                "ApiKey",
                options.ApiKeyProvider,
                options.ApiKey ?? EnvironmentVariables.Get("ALPHAAI_API_KEY"));
    }
}
