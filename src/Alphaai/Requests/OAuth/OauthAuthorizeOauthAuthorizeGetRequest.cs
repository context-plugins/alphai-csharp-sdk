namespace Alphaai.Requests.OAuth;

/// <summary>
/// The inputs of the OauthAuthorizeOauthAuthorizeGet operation.
/// </summary>
public sealed record OauthAuthorizeOauthAuthorizeGetRequest
{
    public required string ResponseType { get; init; }

    public required string ClientId { get; init; }

    public required string RedirectUri { get; init; }

    public required string CodeChallenge { get; init; }

    public required string CodeChallengeMethod { get; init; }

    public string Scope { get; init; } = "tools.read";

    public string? State { get; init; }

    public string? Handoff { get; init; }
}
