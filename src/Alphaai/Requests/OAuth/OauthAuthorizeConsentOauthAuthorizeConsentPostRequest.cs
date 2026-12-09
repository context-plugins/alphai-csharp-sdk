using Alphaai.Models.Enums;

namespace Alphaai.Requests.OAuth;

/// <summary>
/// The inputs of the OauthAuthorizeConsentOauthAuthorizeConsentPost operation.
/// </summary>
public sealed record OauthAuthorizeConsentOauthAuthorizeConsentPostRequest
{
    public required ContentType ContentType { get; init; }

    public required string Intent { get; init; }

    public required string Csrf { get; init; }

    public required string Decision { get; init; }
}
