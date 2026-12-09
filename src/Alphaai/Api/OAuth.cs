using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Alphaai.Core;
using Alphaai.Core.Authentication;
using Alphaai.Core.ErrorResponse;
using Alphaai.Core.Exceptions;
using Alphaai.Core.Models;
using Alphaai.Core.Request;
using Alphaai.Core.Response;
using Alphaai.Errors;
using Alphaai.Requests.OAuth;

namespace Alphaai.Api;

public sealed class OAuth
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal OAuth(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// internal_list_user_grants_oauth_internal_users__user_id__grants_get
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError"/> when the server returns an error response.</exception>
    public Task<JsonElement> InternalListUserGrantsOauthInternalUsersUserIdGrantsGet(InternalListUserGrantsOauthInternalUsersUserIdGrantsGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/internal/users/{user_id}/grants"),
            [new TemplateParam("user_id", request.UserId)],
            [],
            [
                new HeaderParam("X-Internal-Ts", request.XInternalTs),
                new HeaderParam("X-Internal-Sig", request.XInternalSig),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// internal_revoke_user_grant_oauth_internal_users__user_id__grants__client_id__delete
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError"/> when the server returns an error response.</exception>
    public Task<JsonElement> InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDelete(InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/internal/users/{user_id}/grants/{client_id}"),
            [new TemplateParam("user_id", request.UserId), new TemplateParam("client_id", request.ClientId)],
            [],
            [
                new HeaderParam("X-Internal-Ts", request.XInternalTs),
                new HeaderParam("X-Internal-Sig", request.XInternalSig),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// oauth_authorize_consent_oauth_authorize_consent_post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OauthAuthorizeConsentOauthAuthorizeConsentPostError"/> when the server returns an error response.</exception>
    public Task<JsonElement> OauthAuthorizeConsentOauthAuthorizeConsentPost(OauthAuthorizeConsentOauthAuthorizeConsentPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/authorize/consent"),
            [],
            [],
            [new HeaderParam("Content-Type", request.ContentType), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("intent", request.Intent),
                new Param("csrf", request.Csrf),
                new Param("decision", request.Decision)),
            JsonResponse.Create<JsonElement>(),
            OauthAuthorizeConsentOauthAuthorizeConsentPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// oauth_authorize_oauth_authorize_get
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OauthAuthorizeOauthAuthorizeGetError"/> when the server returns an error response.</exception>
    public Task<JsonElement> OauthAuthorizeOauthAuthorizeGet(OauthAuthorizeOauthAuthorizeGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/authorize"),
            [],
            [
                new Param("response_type", request.ResponseType),
                new Param("client_id", request.ClientId),
                new Param("redirect_uri", request.RedirectUri),
                new Param("code_challenge", request.CodeChallenge),
                new Param("code_challenge_method", request.CodeChallengeMethod),
                new Param("scope", request.Scope),
                new Param("state", request.State),
                new Param("handoff", request.Handoff),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            OauthAuthorizeOauthAuthorizeGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// oauth_introspect_oauth_introspect_post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OauthIntrospectOauthIntrospectPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RFC 7662 introspection — INTERNAL ONLY.
    /// <para>
    /// Per RFC 7662 §2.1 this endpoint must authenticate the caller. We require
    /// an HMAC over ``f'{ts}:{token}'`` using ``MCP_BACKEND_SHARED_SECRET`` in
    /// headers ``X-Internal-Sig`` + ``X-Internal-Ts``. Public OAuth clients are
    /// expected to use the JWT directly (audience/issuer validation gives them
    /// everything they need); this endpoint exists for the backend's own use.
    /// </para>
    /// </remarks>
    public Task<JsonElement> OauthIntrospectOauthIntrospectPost(OauthIntrospectOauthIntrospectPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/introspect"),
            [],
            [],
            [
                new HeaderParam("Content-Type", request.ContentType),
                new HeaderParam("X-Internal-Ts", request.XInternalTs),
                new HeaderParam("X-Internal-Sig", request.XInternalSig),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("token", request.Token)),
            JsonResponse.Create<JsonElement>(),
            OauthIntrospectOauthIntrospectPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// oauth_register_oauth_register_post
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<JsonElement> OauthRegisterOauthRegisterPost(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/register"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// oauth_revoke_oauth_revoke_post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OauthRevokeOauthRevokePostError"/> when the server returns an error response.</exception>
    public Task<JsonElement> OauthRevokeOauthRevokePost(OauthRevokeOauthRevokePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/revoke"),
            [],
            [],
            [new HeaderParam("Content-Type", request.ContentType), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("token", request.Token), new Param("client_id", request.ClientId)),
            JsonResponse.Create<JsonElement>(),
            OauthRevokeOauthRevokePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// oauth_token_oauth_token_post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OauthTokenOauthTokenPostError"/> when the server returns an error response.</exception>
    public Task<JsonElement> OauthTokenOauthTokenPost(OauthTokenOauthTokenPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/oauth/token"),
            [],
            [],
            [new HeaderParam("Content-Type", request.ContentType), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("grant_type", request.GrantType),
                new Param("code", request.Code),
                new Param("code_verifier", request.CodeVerifier),
                new Param("redirect_uri", request.RedirectUri),
                new Param("refresh_token", request.RefreshToken),
                new Param("client_id", request.ClientId)),
            JsonResponse.Create<JsonElement>(),
            OauthTokenOauthTokenPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
