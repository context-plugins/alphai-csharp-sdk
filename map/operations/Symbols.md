<!-- Generated file — do not edit; regenerated with the SDK. -->

# Symbols — operations

Accessor: `client.Symbols` · Source: `src/Alphaai/Api/Symbols.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiSymbols

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbols(GetApiSymbolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `search` ← `Search`
- **Returns**: `IReadOnlyList<Symbol>`
- **Error**: `ApiException<GetApiSymbolsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsRequest.cs` |
| `Symbol` | `src/Alphaai/Models/Symbol.cs` |
| `GetApiSymbolsError` | `src/Alphaai/Errors/GetApiSymbolsError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsByTicker

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsByTicker(GetApiSymbolsByTickerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `Symbol`
- **Error**: `ApiException<GetApiSymbolsByTickerError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsByTickerRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsByTickerRequest.cs` |
| `Symbol` | `src/Alphaai/Models/Symbol.cs` |
| `GetApiSymbolsByTickerError` | `src/Alphaai/Errors/GetApiSymbolsByTickerError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsByTickerEarnings

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsByTickerEarnings(GetApiSymbolsByTickerEarningsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `TickerEarningsHistory`
- **Error**: `ApiException<GetApiSymbolsByTickerEarningsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsByTickerEarningsRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsByTickerEarningsRequest.cs` |
| `TickerEarningsHistory` | `src/Alphaai/Models/TickerEarningsHistory.cs` |
| `GetApiSymbolsByTickerEarningsError` | `src/Alphaai/Errors/GetApiSymbolsByTickerEarningsError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsByTickerEarningsLatest

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsByTickerEarningsLatest(GetApiSymbolsByTickerEarningsLatestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `ApiSymbolsEarningsLatestResponse`
- **Error**: `ApiException<GetApiSymbolsByTickerEarningsLatestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsByTickerEarningsLatestRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsByTickerEarningsLatestRequest.cs` |
| `ApiSymbolsEarningsLatestResponse` | `src/Alphaai/Models/ApiSymbolsEarningsLatestResponse.cs` |
| `GetApiSymbolsByTickerEarningsLatestError` | `src/Alphaai/Errors/GetApiSymbolsByTickerEarningsLatestError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsByTickerInsiderSummary

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsByTickerInsiderSummary(GetApiSymbolsByTickerInsiderSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `TickerInsiderSummary`
- **Error**: `ApiException<GetApiSymbolsByTickerInsiderSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsByTickerInsiderSummaryRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsByTickerInsiderSummaryRequest.cs` |
| `TickerInsiderSummary` | `src/Alphaai/Models/TickerInsiderSummary.cs` |
| `GetApiSymbolsByTickerInsiderSummaryError` | `src/Alphaai/Errors/GetApiSymbolsByTickerInsiderSummaryError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsByTickerInsiderTrades

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsByTickerInsiderTrades(GetApiSymbolsByTickerInsiderTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `side` ← `Side`, `cursor` ← `Cursor`, `page_size` ← `PageSize`
- **Returns**: `TickerInsiderTrades`
- **Error**: `ApiException<GetApiSymbolsByTickerInsiderTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsByTickerInsiderTradesRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsByTickerInsiderTradesRequest.cs` |
| `Side2GetApiSymbolsByTickerInsiderTrades` | `src/Alphaai/Models/Enums/Side2GetApiSymbolsByTickerInsiderTrades.cs` |
| `TickerInsiderTrades` | `src/Alphaai/Models/TickerInsiderTrades.cs` |
| `GetApiSymbolsByTickerInsiderTradesError` | `src/Alphaai/Errors/GetApiSymbolsByTickerInsiderTradesError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsByTickerPeers

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsByTickerPeers(GetApiSymbolsByTickerPeersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `SymbolPeers`
- **Error**: `ApiException<GetApiSymbolsByTickerPeersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsByTickerPeersRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsByTickerPeersRequest.cs` |
| `SymbolPeers` | `src/Alphaai/Models/SymbolPeers.cs` |
| `GetApiSymbolsByTickerPeersError` | `src/Alphaai/Errors/GetApiSymbolsByTickerPeersError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsByTickerSentimentSummary

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsByTickerSentimentSummary(GetApiSymbolsByTickerSentimentSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `TickerSentimentSummary`
- **Error**: `ApiException<GetApiSymbolsByTickerSentimentSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsByTickerSentimentSummaryRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsByTickerSentimentSummaryRequest.cs` |
| `TickerSentimentSummary` | `src/Alphaai/Models/TickerSentimentSummary.cs` |
| `GetApiSymbolsByTickerSentimentSummaryError` | `src/Alphaai/Errors/GetApiSymbolsByTickerSentimentSummaryError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsDirectory

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsDirectory(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SymbolDirectory`
- **Error**: `ApiException<GetApiSymbolsDirectoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SymbolDirectory` | `src/Alphaai/Models/SymbolDirectory.cs` |
| `GetApiSymbolsDirectoryError` | `src/Alphaai/Errors/GetApiSymbolsDirectoryError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiSymbolsSectorsBySlug

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiSymbolsSectorsBySlug(GetApiSymbolsSectorsBySlugRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`
- **Query params (wire ← C#)**: `page` ← `Page`
- **Returns**: `SectorSymbols`
- **Error**: `ApiException<GetApiSymbolsSectorsBySlugError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiSymbolsSectorsBySlugRequest` | `src/Alphaai/Requests/Symbols/GetApiSymbolsSectorsBySlugRequest.cs` |
| `SectorSymbols` | `src/Alphaai/Models/SectorSymbols.cs` |
| `GetApiSymbolsSectorsBySlugError` | `src/Alphaai/Errors/GetApiSymbolsSectorsBySlugError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

