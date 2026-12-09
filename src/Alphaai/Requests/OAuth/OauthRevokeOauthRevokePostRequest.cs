using Alphaai.Models.Enums;

namespace Alphaai.Requests.OAuth;

/// <summary>
/// The inputs of the OauthRevokeOauthRevokePost operation.
/// </summary>
public sealed record OauthRevokeOauthRevokePostRequest
{
    public required ContentType ContentType { get; init; }

    public required string Token { get; init; }

    public string? ClientId { get; init; }
}
