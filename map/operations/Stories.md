<!-- Generated file — do not edit; regenerated with the SDK. -->

# Stories — operations

Accessor: `client.Stories` · Source: `src/Alphaai/Api/Stories.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiStories

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiStories(GetApiStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `page_size` ← `PageSize`
- **Returns**: `StoriesPage`
- **Error**: `ApiException<GetApiStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiStoriesRequest` | `src/Alphaai/Requests/Stories/GetApiStoriesRequest.cs` |
| `StoriesPage` | `src/Alphaai/Models/StoriesPage.cs` |
| `GetApiStoriesError` | `src/Alphaai/Errors/GetApiStoriesError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiStoriesByStoryId

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiStoriesByStoryId(GetApiStoriesByStoryIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryId`
- **Returns**: `ApiStoriesResponse`
- **Error**: `ApiException<GetApiStoriesByStoryIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 429] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiStoriesByStoryIdRequest` | `src/Alphaai/Requests/Stories/GetApiStoriesByStoryIdRequest.cs` |
| `ApiStoriesResponse` | `src/Alphaai/Models/ApiStoriesResponse.cs` |
| `GetApiStoriesByStoryIdError` | `src/Alphaai/Errors/GetApiStoriesByStoryIdError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiStoriesByStoryIdMaterials

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiStoriesByStoryIdMaterials(GetApiStoriesByStoryIdMaterialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `page_size` ← `PageSize`
- **Returns**: `StoryMaterials`
- **Error**: `ApiException<GetApiStoriesByStoryIdMaterialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiStoriesByStoryIdMaterialsRequest` | `src/Alphaai/Requests/Stories/GetApiStoriesByStoryIdMaterialsRequest.cs` |
| `StoryMaterials` | `src/Alphaai/Models/StoryMaterials.cs` |
| `GetApiStoriesByStoryIdMaterialsError` | `src/Alphaai/Errors/GetApiStoriesByStoryIdMaterialsError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiStoriesTop

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiStoriesTop(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TopStories`
- **Error**: `ApiException<GetApiStoriesTopError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TopStories` | `src/Alphaai/Models/TopStories.cs` |
| `GetApiStoriesTopError` | `src/Alphaai/Errors/GetApiStoriesTopError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

