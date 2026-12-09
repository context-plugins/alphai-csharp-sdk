namespace Alphaai.Requests.OAuth;

/// <summary>
/// The inputs of the InternalListUserGrantsOauthInternalUsersUserIdGrantsGet operation.
/// </summary>
public sealed record InternalListUserGrantsOauthInternalUsersUserIdGrantsGetRequest
{
    public required int UserId { get; init; }

    public string? XInternalTs { get; init; }

    public string? XInternalSig { get; init; }
}
