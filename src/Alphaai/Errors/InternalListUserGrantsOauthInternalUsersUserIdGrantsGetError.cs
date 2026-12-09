using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Alphaai.Core.ErrorResponse;
using Alphaai.Core.Models;
using Alphaai.Models;

namespace Alphaai.Errors;

public sealed class InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError : ApiError
{
    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError(Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpValidationErrorValue = httpValidationErrorValue;
    }

    private static InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError AsHttpValidationError(HttpValidationError value) =>
        new(Optional<HttpValidationError>.Some(value), default);

    private static InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError AsFallback(RawError value) =>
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
                $"{nameof(InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError)} holds no value.")
        };

    public void Match(Action<HttpValidationError> onHttpValidationError, Action<RawError> otherwise)
    {
        if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError)} holds no value.");
    }

    private static Task<InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError> Response { get; } = new(
        Create);
}
