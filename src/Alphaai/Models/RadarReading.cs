using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record RadarReading
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sector")]
    public required string Sector
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market")]
    public required string Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market_exposure_baseline")]
    public required int MarketExposureBaseline { get; init; }

    [JsonPropertyName("market_exposure_current")]
    public required int MarketExposureCurrent { get; init; }

    [JsonPropertyName("collection")]
    public required RadarCollection Collection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("stories")]
    public required int Stories { get; init; }

    [JsonPropertyName("articles")]
    public required int Articles { get; init; }

    [JsonPropertyName("outlets")]
    public required int Outlets { get; init; }

    [JsonPropertyName("model_stories")]
    public required int ModelStories { get; init; }

    [JsonPropertyName("model_outlets")]
    public required int ModelOutlets { get; init; }

    [JsonPropertyName("baseline_stories")]
    public required int BaselineStories { get; init; }

    [JsonPropertyName("baseline_active_days")]
    public required int BaselineActiveDays { get; init; }

    [JsonPropertyName("stories_per_window_unadjusted")]
    public required double StoriesPerWindowUnadjusted { get; init; }

    [JsonPropertyName("stories_expected")]
    public required double StoriesExpected { get; init; }

    [JsonPropertyName("tail_probability")]
    public required double TailProbability { get; init; }

    [JsonPropertyName("news_z")]
    public required double NewsZ { get; init; }

    [JsonPropertyName("anomaly_reason")]
    public required string AnomalyReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("candidate_news_spike")]
    public required bool CandidateNewsSpike { get; init; }

    [JsonPropertyName("sent")]
    public required RadarSentiment Sent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sent_prev")]
    public required RadarSentiment SentPrev
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sent_delta")]
    public required double SentDelta { get; init; }

    [JsonPropertyName("evidence_uids")]
    public required IReadOnlyList<string> EvidenceUids
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("evidence")]
    public required IReadOnlyList<RadarEvidence> Evidence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_context")]
    public RadarTickerContext? EventContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RadarReading? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Sector.ValueEquals(other.Sector)
            && Market.ValueEquals(other.Market)
            && MarketExposureBaseline.ValueEquals(other.MarketExposureBaseline)
            && MarketExposureCurrent.ValueEquals(other.MarketExposureCurrent)
            && Collection.ValueEquals(other.Collection)
            && Stories.ValueEquals(other.Stories)
            && Articles.ValueEquals(other.Articles)
            && Outlets.ValueEquals(other.Outlets)
            && ModelStories.ValueEquals(other.ModelStories)
            && ModelOutlets.ValueEquals(other.ModelOutlets)
            && BaselineStories.ValueEquals(other.BaselineStories)
            && BaselineActiveDays.ValueEquals(other.BaselineActiveDays)
            && StoriesPerWindowUnadjusted.ValueEquals(other.StoriesPerWindowUnadjusted)
            && StoriesExpected.ValueEquals(other.StoriesExpected)
            && TailProbability.ValueEquals(other.TailProbability)
            && NewsZ.ValueEquals(other.NewsZ)
            && AnomalyReason.ValueEquals(other.AnomalyReason)
            && CandidateNewsSpike.ValueEquals(other.CandidateNewsSpike)
            && Sent.ValueEquals(other.Sent)
            && SentPrev.ValueEquals(other.SentPrev)
            && SentDelta.ValueEquals(other.SentDelta)
            && EvidenceUids.ValueEquals(other.EvidenceUids)
            && Name.ValueEquals(other.Name)
            && Evidence.ValueEquals(other.Evidence)
            && EventContext.ValueEquals(other.EventContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Sector);
        hash.AddValue(Market);
        hash.AddValue(MarketExposureBaseline);
        hash.AddValue(MarketExposureCurrent);
        hash.AddValue(Collection);
        hash.AddValue(Stories);
        hash.AddValue(Articles);
        hash.AddValue(Outlets);
        hash.AddValue(ModelStories);
        hash.AddValue(ModelOutlets);
        hash.AddValue(BaselineStories);
        hash.AddValue(BaselineActiveDays);
        hash.AddValue(StoriesPerWindowUnadjusted);
        hash.AddValue(StoriesExpected);
        hash.AddValue(TailProbability);
        hash.AddValue(NewsZ);
        hash.AddValue(AnomalyReason);
        hash.AddValue(CandidateNewsSpike);
        hash.AddValue(Sent);
        hash.AddValue(SentPrev);
        hash.AddValue(SentDelta);
        hash.AddValue(EvidenceUids);
        hash.AddValue(Name);
        hash.AddValue(Evidence);
        hash.AddValue(EventContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
