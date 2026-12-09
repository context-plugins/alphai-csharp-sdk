using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Enum;

namespace Alphaai.Models.Enums;

/// <summary>
/// Response format. <c>json</c> (default) is the page described below.
/// <c>csv</c> streams the same feed as a file: one row per insider event,
/// the same filters (<c>symbol</c>, <c>min_relevance</c>, <c>is_10b5_1</c>,
/// <c>from_date</c>/<c>to_date</c>, <c>sort</c>, <c>cursor</c>), walked page by page on
/// the server up to your plan's <b>row cap</b> — Free 500, Basic 2 000,
/// Pro 10 000 rows per file — inside your plan's archive horizon
/// (30 / 90 / 180 days). <c>page_size</c> has no effect on CSV. One
/// request counts once against your rate limit, whatever the file's
/// length.
/// <para>
/// Where a JSON page past the horizon returns 403, the file stops at the horizon and the
/// response headers say so (<c>X-Alphai-Truncated: archive_horizon</c>).
/// Validation errors (a bad cursor, an inverted window, a window with
/// <c>sort=ingested</c>) are the same 400 JSON bodies as for <c>format=json</c>,
/// sent before any row.
/// </para>
/// <para>
/// Concurrent feed changes or a connection error can interrupt the
/// stream after headers are sent. Accept a file only after the stream
/// completes and the number of parsed CSV data rows matches
/// <c>X-Alphai-Rows</c>. Otherwise discard the partial file and retry the
/// original request; do not advance to <c>X-Alphai-Next-Cursor</c>.
/// </para>
/// <para>
/// Response: <c>Content-Type: text/csv; charset=utf-8</c>,
/// <c>Content-Disposition: attachment; filename="alphai-insider-&lt;date&gt;.csv"</c>,
/// <c>Cache-Control: private, no-store</c>, plus the <c>X-Alphai-*</c> headers
/// listed under the 200 response: <c>X-Alphai-Rows</c> (data rows in the
/// file), <c>X-Alphai-Row-Cap</c> (your plan's cap), <c>X-Alphai-Truncated</c>
/// (<c>row_cap</c> — more rows exist, continue with the cursor;
/// <c>archive_horizon</c> — the walk reached your plan's archive depth;
/// <c>false</c> — the file holds everything the filters select) and
/// <c>X-Alphai-Next-Cursor</c> (present when there is more: the same token
/// a JSON page would have returned at that position, so you can
/// continue in either format).
/// </para>
/// <para>
/// Columns, in order: <c>uid</c>, <c>time_published</c>, <c>tickers</c>
/// (<c>|</c>-joined), <c>title</c>, <c>url</c>, <c>category</c>, <c>relevance_score</c>,
/// <c>side</c>, <c>transaction_code</c>, <c>shares</c>, <c>avg_price_usd</c>,
/// <c>total_value_usd</c>, <c>is_10b5_1</c>, <c>insider_name</c>, <c>insider_title</c>,
/// <c>is_officer</c>, <c>is_director</c>, <c>is_ten_percent_owner</c>,
/// <c>transaction_date</c>, <c>filed_at</c>, <c>late_filing</c>, <c>summary</c> — the
/// JSON item's fields and its <c>insider</c> block flattened (event
/// columns are empty for a row without a block). RFC 4180 quoting,
/// LF line endings, UTF-8, timestamps in ISO 8601 UTC (<c>Z</c>),
/// booleans <c>true</c>/<c>false</c>, an empty cell for null, never the article
/// body. A free-text cell that begins with <c>=</c>, <c>+</c>, <c>-</c>, <c>@</c> or a
/// tab is prefixed with an apostrophe so it cannot run as a formula
/// when the file is opened in a spreadsheet.
/// </para>
/// <para>
/// Select the format with this parameter only: an <c>Accept: text/csv</c>
/// header on its own still returns JSON, and a client that sends
/// <c>Accept: application/json</c> together with <c>format=csv</c> gets 406.
/// With <c>sort=ingested</c> and no cursor the file holds the newest rows
/// (up to the cap) in ingest order and the cursor parks at the head,
/// like the JSON prime page; with a cursor it holds everything since
/// that position, with rows older than your archive horizon skipped
/// and reported as <c>archive_horizon</c>.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatGetApiNewsInsider>))]
public sealed class FormatGetApiNewsInsider : OpenStringEnum<FormatGetApiNewsInsider>
{
    private FormatGetApiNewsInsider(string value) : base(value)
    {
    }

    public static readonly FormatGetApiNewsInsider Json = new("json");

    public static readonly FormatGetApiNewsInsider Csv = new("csv");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onCsv, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
