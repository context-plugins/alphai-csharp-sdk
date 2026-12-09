<!-- Generated file — do not edit; regenerated with the SDK. -->

# Calendar — operations

Accessor: `client.Calendar` · Source: `src/Alphaai/Api/Calendar.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiCalendar

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiCalendar(GetApiCalendarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from_date` ← `FromDate`, `to_date` ← `ToDate`, `event_key` ← `EventKey`, `importance` ← `Importance`, `country` ← `Country`
- **Returns**: `CalendarEvents`
- **Error**: `ApiException<GetApiCalendarError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiCalendarRequest` | `src/Alphaai/Requests/Calendar/GetApiCalendarRequest.cs` |
| `ImportanceGetApiCalendar` | `src/Alphaai/Models/Enums/ImportanceGetApiCalendar.cs` |
| `CountryGetApiCalendar` | `src/Alphaai/Models/Enums/CountryGetApiCalendar.cs` |
| `CalendarEvents` | `src/Alphaai/Models/CalendarEvents.cs` |
| `GetApiCalendarError` | `src/Alphaai/Errors/GetApiCalendarError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

### GetApiCalendarEarnings

- **Auth**: `options.ApiKey`
- **Signature**: `GetApiCalendarEarnings(GetApiCalendarEarningsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from_date` ← `FromDate`, `to_date` ← `ToDate`, `ticker` ← `Ticker`, `sector` ← `Sector`, `detail` ← `Detail`
- **Returns**: `EarningsCalendar`
- **Error**: `ApiException<GetApiCalendarEarningsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiCalendarEarningsRequest` | `src/Alphaai/Requests/Calendar/GetApiCalendarEarningsRequest.cs` |
| `DetailGetApiCalendarEarnings` | `src/Alphaai/Models/Enums/DetailGetApiCalendarEarnings.cs` |
| `EarningsCalendar` | `src/Alphaai/Models/EarningsCalendar.cs` |
| `GetApiCalendarEarningsError` | `src/Alphaai/Errors/GetApiCalendarEarningsError.cs` |
| `Error` | `src/Alphaai/Models/Error.cs` |

