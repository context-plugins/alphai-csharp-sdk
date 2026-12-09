using System;
using System.Text.Json.Serialization;
using Alphaai.Core.Models;
using Alphaai.Core.Validation;
using Alphaai.Core.Validation.Attributes;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// One scheduled occurrence of a US macro release. <c>uid</c> is a stable, opaque occurrence id — reschedules update the row in place, so the uid is safe to store and link. <c>phase</c> is computed against request time and only says whether the scheduled moment passed; check <c>schedule_status</c> first (a <c>cancelled</c> row's phase is meaningless).
/// </summary>
public record CalendarEvent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uid")]
    public string? Uid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_key")]
    public EventKey? EventKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// What the release covers, machine-readable: a month (<c>2026-07</c>), a quarter (<c>2026-Q2</c>), or — for weekly claims — the reference week-ending Saturday (<c>2026-07-25</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference_period")]
    public string? ReferencePeriod { get; init; }

    /// <summary>
    /// GDP only — <c>advance</c>, <c>second</c> or <c>third</c>; null elsewhere.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("release_stage")]
    public string? ReleaseStage { get; init; }

    /// <summary>
    /// Official release moment (UTC; 08:30 / 10:00 / 14:00 ET converted).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_at")]
    public DateTimeOffset? ScheduledAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phase")]
    public Phase? Phase { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule_status")]
    public ScheduleStatus? ScheduleStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule_basis")]
    public ScheduleBasis? ScheduleBasis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importance")]
    public Importance? Importance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public NewsCategory? Category { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    /// <summary>
    /// The agency's own schedule page for the series.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_url")]
    [Format(FormatKind.Uri)]
    public string? SourceUrl { get; init; }

    /// <summary>
    /// FOMC decisions only — the 14:30 ET press conference; null elsewhere.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("press_conference_at")]
    public DateTimeOffset? PressConferenceAt { get; init; }

    /// <summary>
    /// FOMC decisions only — true when the meeting carries a Summary of Economic Projections (the "dot plot").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_sep")]
    public bool? HasSep { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
