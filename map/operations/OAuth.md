<!-- Generated file — do not edit; regenerated with the SDK. -->

# OAuth — operations

Accessor: `client.OAuth` · Source: `src/Alphaai/Api/OAuth.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### InternalListUserGrantsOauthInternalUsersUserIdGrantsGet

- **Server group**: `Secondary`
- **Signature**: `InternalListUserGrantsOauthInternalUsersUserIdGrantsGet(InternalListUserGrantsOauthInternalUsersUserIdGrantsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InternalListUserGrantsOauthInternalUsersUserIdGrantsGetRequest` | `src/Alphaai/Requests/OAuth/InternalListUserGrantsOauthInternalUsersUserIdGrantsGetRequest.cs` |
| `InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError` | `src/Alphaai/Errors/InternalListUserGrantsOauthInternalUsersUserIdGrantsGetError.cs` |
| `HttpValidationError` | `src/Alphaai/Models/HttpValidationError.cs` |

### InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDelete

- **Server group**: `Secondary`
- **Signature**: `InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDelete(InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `ClientId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteRequest` | `src/Alphaai/Requests/OAuth/InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteRequest.cs` |
| `InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError` | `src/Alphaai/Errors/InternalRevokeUserGrantOauthInternalUsersUserIdGrantsClientIdDeleteError.cs` |
| `HttpValidationError` | `src/Alphaai/Models/HttpValidationError.cs` |

### OauthAuthorizeConsentOauthAuthorizeConsentPost

- **Server group**: `Secondary`
- **Signature**: `OauthAuthorizeConsentOauthAuthorizeConsentPost(OauthAuthorizeConsentOauthAuthorizeConsentPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContentType`, `Intent`, `Csrf`, `Decision`
- **Returns**: `JsonElement`
- **Error**: `ApiException<OauthAuthorizeConsentOauthAuthorizeConsentPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OauthAuthorizeConsentOauthAuthorizeConsentPostRequest` | `src/Alphaai/Requests/OAuth/OauthAuthorizeConsentOauthAuthorizeConsentPostRequest.cs` |
| `ContentType` | `src/Alphaai/Models/Enums/ContentType.cs` |
| `OauthAuthorizeConsentOauthAuthorizeConsentPostError` | `src/Alphaai/Errors/OauthAuthorizeConsentOauthAuthorizeConsentPostError.cs` |
| `HttpValidationError` | `src/Alphaai/Models/HttpValidationError.cs` |

### OauthAuthorizeOauthAuthorizeGet

- **Server group**: `Secondary`
- **Signature**: `OauthAuthorizeOauthAuthorizeGet(OauthAuthorizeOauthAuthorizeGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResponseType`, `ClientId`, `RedirectUri`, `CodeChallenge`, `CodeChallengeMethod`
- **Query params (wire ← C#)**: `response_type` ← `ResponseType`, `client_id` ← `ClientId`, `redirect_uri` ← `RedirectUri`, `code_challenge` ← `CodeChallenge`, `code_challenge_method` ← `CodeChallengeMethod`, `scope` ← `Scope`, `state` ← `State`, `handoff` ← `Handoff`
- **Returns**: `JsonElement`
- **Error**: `ApiException<OauthAuthorizeOauthAuthorizeGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OauthAuthorizeOauthAuthorizeGetRequest` | `src/Alphaai/Requests/OAuth/OauthAuthorizeOauthAuthorizeGetRequest.cs` |
| `OauthAuthorizeOauthAuthorizeGetError` | `src/Alphaai/Errors/OauthAuthorizeOauthAuthorizeGetError.cs` |
| `HttpValidationError` | `src/Alphaai/Models/HttpValidationError.cs` |

### OauthIntrospectOauthIntrospectPost

- **Server group**: `Secondary`
- **Signature**: `OauthIntrospectOauthIntrospectPost(OauthIntrospectOauthIntrospectPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContentType`, `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<OauthIntrospectOauthIntrospectPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OauthIntrospectOauthIntrospectPostRequest` | `src/Alphaai/Requests/OAuth/OauthIntrospectOauthIntrospectPostRequest.cs` |
| `ContentType` | `src/Alphaai/Models/Enums/ContentType.cs` |
| `OauthIntrospectOauthIntrospectPostError` | `src/Alphaai/Errors/OauthIntrospectOauthIntrospectPostError.cs` |
| `HttpValidationError` | `src/Alphaai/Models/HttpValidationError.cs` |

### OauthRegisterOauthRegisterPost

- **Server group**: `Secondary`
- **Signature**: `OauthRegisterOauthRegisterPost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### OauthRevokeOauthRevokePost

- **Server group**: `Secondary`
- **Signature**: `OauthRevokeOauthRevokePost(OauthRevokeOauthRevokePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContentType`, `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<OauthRevokeOauthRevokePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OauthRevokeOauthRevokePostRequest` | `src/Alphaai/Requests/OAuth/OauthRevokeOauthRevokePostRequest.cs` |
| `ContentType` | `src/Alphaai/Models/Enums/ContentType.cs` |
| `OauthRevokeOauthRevokePostError` | `src/Alphaai/Errors/OauthRevokeOauthRevokePostError.cs` |
| `HttpValidationError` | `src/Alphaai/Models/HttpValidationError.cs` |

### OauthTokenOauthTokenPost

- **Server group**: `Secondary`
- **Signature**: `OauthTokenOauthTokenPost(OauthTokenOauthTokenPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContentType`
- **Returns**: `JsonElement`
- **Error**: `ApiException<OauthTokenOauthTokenPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OauthTokenOauthTokenPostRequest` | `src/Alphaai/Requests/OAuth/OauthTokenOauthTokenPostRequest.cs` |
| `ContentType` | `src/Alphaai/Models/Enums/ContentType.cs` |
| `OauthTokenOauthTokenPostError` | `src/Alphaai/Errors/OauthTokenOauthTokenPostError.cs` |
| `HttpValidationError` | `src/Alphaai/Models/HttpValidationError.cs` |

