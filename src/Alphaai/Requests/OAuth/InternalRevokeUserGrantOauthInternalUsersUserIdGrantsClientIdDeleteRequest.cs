namespace Alphaai.Requests.OAuth;

/// <summary>
/// The inputs of the InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDelete operation.
/// </summary>
public sealed record InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteRequest
{
    public required int UserId { get; init; }

    public required string ClientId { get; init; }

    public string? XInternalTs { get; init; }

    public string? XInternalSig { get; init; }
}
