<!-- Generated file — do not edit; regenerated with the SDK. -->

# News — operations

Accessor: `client.News` · Source: `src/Alphaai/Api/News.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiNews

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNews(GetApiNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `symbol` ← `Symbol`, `category` ← `Category`, `exclude_categories` ← `ExcludeCategories`, `min_relevance` ← `MinRelevance`, `page_size` ← `PageSize`, `collapse` ← `Collapse`, `collapse_stories` ← `CollapseStories`, `sort` ← `Sort`, `from_date` ← `FromDate`, `to_date` ← `ToDate`, `source_type` ← `SourceType`, `item` ← `Item`
- **Returns**: `NewsPagination`
- **Error**: `ApiException<GetApiNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsRequest` | `src/Alphaai/Requests/News/GetApiNewsRequest.cs` |
| `NewsCategory` | `src/Alphaai/Models/Enums/NewsCategory.cs` |
| `CollapseGetApiNews` | `src/Alphaai/Models/Enums/CollapseGetApiNews.cs` |
| `Sort1GetApiNews` | `src/Alphaai/Models/Enums/Sort1GetApiNews.cs` |
| `NewsSourceType` | `src/Alphaai/Models/Enums/NewsSourceType.cs` |
| `NewsPagination` | `src/Alphaai/Models/NewsPagination.cs` |
| `GetApiNewsError` | `src/Alphaai/Errors/GetApiNewsError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiNewsBrief

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsBrief(GetApiNewsBriefRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tickers`
- **Query params (wire ← C#)**: `tickers` ← `Tickers` (comma-separated), `hours` ← `Hours`, `limit` ← `Limit`
- **Returns**: `WatchlistBriefDto`
- **Error**: `ApiException<GetApiNewsBriefError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsBriefRequest` | `src/Alphaai/Requests/News/GetApiNewsBriefRequest.cs` |
| `WatchlistBriefDto` | `src/Alphaai/Models/WatchlistBriefDto.cs` |
| `GetApiNewsBriefError` | `src/Alphaai/Errors/GetApiNewsBriefError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiNewsByUid

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsByUid(GetApiNewsByUidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `RichNewsArticle`
- **Error**: `ApiException<GetApiNewsByUidError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsByUidRequest` | `src/Alphaai/Requests/News/GetApiNewsByUidRequest.cs` |
| `RichNewsArticle` | `src/Alphaai/Models/RichNewsArticle.cs` |
| `GetApiNewsByUidError` | `src/Alphaai/Errors/GetApiNewsByUidError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiNewsByUidRelated

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsByUidRelated(GetApiNewsByUidRelatedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `ApiNewsRelatedResponse`
- **Error**: `ApiException<GetApiNewsByUidRelatedError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsByUidRelatedRequest` | `src/Alphaai/Requests/News/GetApiNewsByUidRelatedRequest.cs` |
| `ApiNewsRelatedResponse` | `src/Alphaai/Models/ApiNewsRelatedResponse.cs` |
| `GetApiNewsByUidRelatedError` | `src/Alphaai/Errors/GetApiNewsByUidRelatedError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiNewsInsider

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsInsider(GetApiNewsInsiderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `symbol` ← `Symbol`, `min_relevance` ← `MinRelevance`, `is_10b5_1` ← `Is10B51`, `page_size` ← `PageSize`, `sort` ← `Sort`, `from_date` ← `FromDate`, `to_date` ← `ToDate`, `format` ← `Format`
- **Returns**: `NewsPagination`
- **Error**: `ApiException<GetApiNewsInsiderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsInsiderRequest` | `src/Alphaai/Requests/News/GetApiNewsInsiderRequest.cs` |
| `Sort1GetApiNewsInsider` | `src/Alphaai/Models/Enums/Sort1GetApiNewsInsider.cs` |
| `FormatGetApiNewsInsider` | `src/Alphaai/Models/Enums/FormatGetApiNewsInsider.cs` |
| `NewsPagination` | `src/Alphaai/Models/NewsPagination.cs` |
| `GetApiNewsInsiderError` | `src/Alphaai/Errors/GetApiNewsInsiderError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiNewsInsiderClusters

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsInsiderClusters(GetApiNewsInsiderClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `days` ← `Days`, `min_buyers` ← `MinBuyers`, `min_usd` ← `MinUsd`, `pattern` ← `Pattern`, `symbol` ← `Symbol`, `sort` ← `Sort`, `cursor` ← `Cursor`, `page_size` ← `PageSize`
- **Returns**: `InsiderClustersPage`
- **Error**: `ApiException<GetApiNewsInsiderClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsInsiderClustersRequest` | `src/Alphaai/Requests/News/GetApiNewsInsiderClustersRequest.cs` |
| `Pattern1GetApiNewsInsiderClusters` | `src/Alphaai/Models/Enums/Pattern1GetApiNewsInsiderClusters.cs` |
| `Sort3GetApiNewsInsiderClusters` | `src/Alphaai/Models/Enums/Sort3GetApiNewsInsiderClusters.cs` |
| `InsiderClustersPage` | `src/Alphaai/Models/InsiderClustersPage.cs` |
| `GetApiNewsInsiderClustersError` | `src/Alphaai/Errors/GetApiNewsInsiderClustersError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiNewsMacro

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsMacro(GetApiNewsMacroRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `category` ← `Category`, `min_relevance` ← `MinRelevance`, `page_size` ← `PageSize`, `sort` ← `Sort`, `from_date` ← `FromDate`, `to_date` ← `ToDate`
- **Returns**: `NewsPagination`
- **Error**: `ApiException<GetApiNewsMacroError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsMacroRequest` | `src/Alphaai/Requests/News/GetApiNewsMacroRequest.cs` |
| `Sort1GetApiNewsMacro` | `src/Alphaai/Models/Enums/Sort1GetApiNewsMacro.cs` |
| `NewsPagination` | `src/Alphaai/Models/NewsPagination.cs` |
| `GetApiNewsMacroError` | `src/Alphaai/Errors/GetApiNewsMacroError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiNewsSearch

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsSearch(GetApiNewsSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `cursor` ← `Cursor`, `symbol` ← `Symbol`, `category` ← `Category`, `source_type` ← `SourceType`, `item` ← `Item`, `min_relevance` ← `MinRelevance`, `page_size` ← `PageSize`, `collapse` ← `Collapse`, `collapse_stories` ← `CollapseStories`, `from_date` ← `FromDate`, `to_date` ← `ToDate`
- **Returns**: `NewsSearchPage`
- **Error**: `ApiException<GetApiNewsSearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 429] · `TryGetApiNewsSearch503Error1([NotNullWhen(true)] out ApiNewsSearch503Error1? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiNewsSearchRequest` | `src/Alphaai/Requests/News/GetApiNewsSearchRequest.cs` |
| `NewsCategory` | `src/Alphaai/Models/Enums/NewsCategory.cs` |
| `SourceType` | `src/Alphaai/Models/Enums/SourceType.cs` |
| `CollapseGetApiNewsSearch` | `src/Alphaai/Models/Enums/CollapseGetApiNewsSearch.cs` |
| `NewsSearchPage` | `src/Alphaai/Models/NewsSearchPage.cs` |
| `GetApiNewsSearchError` | `src/Alphaai/Errors/GetApiNewsSearchError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |
| `ApiNewsSearch503Error1` | `src/Alphaai/Models/ApiNewsSearch503Error1.cs` |

### GetApiNewsTrending

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiNewsTrending(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<RichNewsArticle>`
- **Error**: `ApiException<GetApiNewsTrendingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RichNewsArticle` | `src/Alphaai/Models/RichNewsArticle.cs` |
| `GetApiNewsTrendingError` | `src/Alphaai/Errors/GetApiNewsTrendingError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

