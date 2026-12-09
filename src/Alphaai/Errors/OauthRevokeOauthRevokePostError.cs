using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Alphaai.Core.ErrorResponse;
using Alphaai.Core.Models;
using Alphaai.Models;

namespace Alphaai.Errors;

public sealed class OauthRevokeOauthRevokePostError : ApiError
{
    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private OauthRevokeOauthRevokePostError(Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpValidationErrorValue = httpValidationErrorValue;
    }

    private static OauthRevokeOauthRevokePostError AsHttpValidationError(HttpValidationError value) =>
        new(Optional<HttpValidationError>.Some(value), default);

    private static OauthRevokeOauthRevokePostError AsFallback(RawError value) =>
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
            _ => throw new InvalidOperationException($"{nameof(OauthRevokeOauthRevokePostError)} holds no value.")
        };

    public void Match(Action<HttpValidationError> onHttpValidationError, Action<RawError> otherwise)
    {
        if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(OauthRevokeOauthRevokePostError)} holds no value.");
    }

    private static Task<OauthRevokeOauthRevokePostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<OauthRevokeOauthRevokePostError> Response { get; } = new(Create);
}
