using Alphaai.Models.Enums;

namespace Alphaai.Requests.OAuth;

/// <summary>
/// The inputs of the OauthTokenOauthTokenPost operation.
/// </summary>
public sealed record OauthTokenOauthTokenPostRequest
{
    public required ContentType ContentType { get; init; }

    public string? GrantType { get; init; }

    public string? Code { get; init; }

    public string? CodeVerifier { get; init; }

    public string? RedirectUri { get; init; }

    public string? RefreshToken { get; init; }

    public string? ClientId { get; init; }
}
