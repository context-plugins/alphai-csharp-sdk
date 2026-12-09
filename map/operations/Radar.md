<!-- Generated file — do not edit; regenerated with the SDK. -->

# Radar — operations

Accessor: `client.Radar` · Source: `src/Alphaai/Api/Radar.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRadarSnapshot

- **Auth**: `options.ApiKey`
- **Signature**: `GetRadarSnapshot(GetRadarSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `window` ← `Window`, `scope` ← `Scope`, `market` ← `Market`, `ticker` ← `Ticker`, `tickers` ← `Tickers`, `search` ← `Search`, `sort` ← `Sort`, `order` ← `Order`, `sentiment` ← `Sentiment`, `min_z` ← `MinZ`, `limit` ← `Limit`, `offset` ← `Offset`, `cursor` ← `Cursor`
- **Returns**: `SnapshotPreviewDto`
- **Error**: `ApiException<GetRadarSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 409, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRadarSnapshotRequest` | `src/Alphaai/Requests/Radar/GetRadarSnapshotRequest.cs` |
| `WindowGetRadarSnapshot` | `src/Alphaai/Models/Enums/WindowGetRadarSnapshot.cs` |
| `ScopeGetRadarSnapshot` | `src/Alphaai/Models/Enums/ScopeGetRadarSnapshot.cs` |
| `MarketGetRadarSnapshot` | `src/Alphaai/Models/Enums/MarketGetRadarSnapshot.cs` |
| `Sort2GetRadarSnapshot` | `src/Alphaai/Models/Enums/Sort2GetRadarSnapshot.cs` |
| `OrderGetRadarSnapshot` | `src/Alphaai/Models/Enums/OrderGetRadarSnapshot.cs` |
| `Sentiment1GetRadarSnapshot` | `src/Alphaai/Models/Enums/Sentiment1GetRadarSnapshot.cs` |
| `SnapshotPreviewDto` | `src/Alphaai/Models/SnapshotPreviewDto.cs` |
| `GetRadarSnapshotError` | `src/Alphaai/Errors/GetRadarSnapshotError.cs` |

