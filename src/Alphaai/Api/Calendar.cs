using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Alphaai.Core;
using Alphaai.Core.Exceptions;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Core.Request;
using Alphaai.Core.Response;
using Alphaai.Errors;
using Alphaai.Models;
using Alphaai.Requests.Calendar;

namespace Alphaai.Api;

/// <summary>
/// Scheduled US macro releases (FOMC, CPI, jobs, GDP, PCE…).
/// </summary>
public sealed class Calendar
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Calendar(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// getApiCalendar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CalendarEvents"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiCalendarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The official forward schedule of US macro releases: FOMC decisions
    /// (with SEP and press-conference markers) and minutes, CPI, PPI, the
    /// jobs report (nonfarm payrolls), GDP estimates (advance/second/third),
    /// PCE, advance retail sales, weekly jobless claims and JOLTS — sourced
    /// from the agencies' own schedule pages (Fed, BLS, BEA, Census, DOL).
    /// <para>
    /// Each occurrence carries a stable <c>uid</c> (<c>US-CPI-2026-07</c>) that
    /// survives reschedules: a moved release keeps its identity, updates
    /// <c>scheduled_at</c> and reports <c>schedule_status</c>. <c>phase</c> says only
    /// whether the scheduled moment has passed (<c>upcoming</c>/<c>elapsed</c>) — it
    /// deliberately does not claim the agency actually published. Pair the
    /// calendar with <c>/api/news/macro/</c> to read what a release meant once
    /// it's out.
    /// </para>
    /// <para>
    /// The window is <c>[from_date, to_date)</c> — from inclusive, to exclusive;
    /// date-only values mean UTC midnight; defaults are today (UTC) → +7
    /// days; the span is capped at 400 days. No pagination: a full year of
    /// every series is ~250 rows (hard cap 500), ordered by <c>scheduled_at</c>
    /// ascending. Cancelled and postponed occurrences stay in the response
    /// with their <c>schedule_status</c>.
    /// </para>
    /// </remarks>
    public Task<CalendarEvents> GetApiCalendar(GetApiCalendarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/calendar/"),
            [],
            [
                new Param("from_date", request.FromDate),
                new Param("to_date", request.ToDate),
                new Param("event_key", request.EventKey),
                new Param("importance", request.Importance),
                new Param("country", request.Country),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CalendarEvents>(),
            GetApiCalendarError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getApiCalendarEarnings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EarningsCalendar"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiCalendarEarningsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Companies with an upcoming report date, by day. Only dates the source
    /// marks as confirmed are listed; estimates are left out, so later days
    /// fill in as companies announce, and a company missing here may still
    /// report. Covers large and actively followed companies, not every listing.
    /// <para>
    /// Today and the 7 days before it also list the companies whose report we
    /// read, on the day the filing landed, with <c>status</c> <c>reported</c>. Set
    /// <c>from_date</c> to reach them; the default window starts today. A company
    /// can appear on a past day and on a later date when the source still
    /// holds that date.
    /// </para>
    /// <para>
    /// One row per company on a day, share classes included. Rows are ordered by
    /// day, then by how much recent news the company drew. There is no pagination:
    /// the window and the calendar's own size bound the response.
    /// </para>
    /// <para>
    /// <c>report_date</c> is a New York market day. <c>session</c> is the expected
    /// session when the source states one, never an exact time. <c>status</c> turns
    /// to <c>reported</c> once the company's SEC filing lands, which can be up to
    /// two days before <c>report_date</c>; <c>reported_at</c> is then that filing's
    /// acceptance time. A company outside SEC filings (a foreign local listing)
    /// stays <c>scheduled</c>.
    /// </para>
    /// <para>
    /// <c>detail=full</c> adds <c>previous_read</c>: the company's own guidance and what
    /// to watch, from our AI read of its previous report. It is not an analyst
    /// estimate. It also adds <c>report_read</c>, the uid, listing, period and verdict
    /// of our read of the report the row is about. Use
    /// <c>/api/symbols/{ticker}/earnings/</c> for the reads themselves and
    /// <c>/api/calendar/</c> for macro releases.
    /// </para>
    /// </remarks>
    public Task<EarningsCalendar> GetApiCalendarEarnings(GetApiCalendarEarningsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/calendar/earnings/"),
            [],
            [
                new Param("from_date", request.FromDate?.ToDate()),
                new Param("to_date", request.ToDate?.ToDate()),
                new Param("ticker", request.Ticker),
                new Param("sector", request.Sector),
                new Param("detail", request.Detail),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EarningsCalendar>(),
            GetApiCalendarEarningsError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
