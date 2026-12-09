using Alphaai.Models.Enums;

namespace Alphaai.Requests.OAuth;

/// <summary>
/// The inputs of the OauthIntrospectOauthIntrospectPost operation.
/// </summary>
public sealed record OauthIntrospectOauthIntrospectPostRequest
{
    public required ContentType ContentType { get; init; }

    public string? XInternalTs { get; init; }

    public string? XInternalSig { get; init; }

    public required string Token { get; init; }
}
