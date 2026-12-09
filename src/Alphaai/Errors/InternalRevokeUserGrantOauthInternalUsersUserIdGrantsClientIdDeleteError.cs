using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Alphaai.Core.ErrorResponse;
using Alphaai.Core.Models;
using Alphaai.Models;

namespace Alphaai.Errors;

public sealed class InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError : ApiError
{
    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError(Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpValidationErrorValue = httpValidationErrorValue;
    }

    private static InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError AsHttpValidationError(HttpValidationError value) =>
        new(Optional<HttpValidationError>.Some(value), default);

    private static InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<HttpValidationError, TResult> onHttpValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError)} holds no value.")
        };

    public void Match(Action<HttpValidationError> onHttpValidationError, Action<RawError> otherwise)
    {
        if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError)} holds no value.");
    }

    private static Task<InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError> Response { get; } = new(
        Create);
}
