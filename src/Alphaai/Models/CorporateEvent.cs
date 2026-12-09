using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

/// <summary>
/// The corporate event an SEC 8-K, a 6-K earnings release or a PR Newswire release reports: a type, who the issuer is in it, and facts quoted from the document. Every quoted value is searched for in the document's text before it is published; a value that is not found there is withheld, and <c>verified</c> says whether that happened. A type settled by the 8-K item alone (<c>shareholder_vote</c> for item 5.07, <c>bankruptcy</c> for 1.03, <c>restructuring</c> for 2.05, <c>listing_notice</c> for 3.01) has no facts. AI-generated from the document; check the filing before acting on a number.
/// </summary>
public record CorporateEvent
{
    [JsonPropertyName("type")]
    public required CorporateEventType Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How far the event has gone, for <c>m_and_a</c> (<c>announced</c>, <c>definitive</c>, <c>completed</c>, <c>terminated</c>) and <c>offering</c> (<c>proposed</c>, <c>priced</c>, <c>closed</c>, <c>terminated</c>). A copy of the <c>stage</c> fact; <c>null</c> for the other types or when the document does not say.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("role")]
    public JsonElement? Role { get; init; }

    /// <summary>
    /// The other party, as named in the document: the target when <c>role</c> is <c>acquirer</c>, the buyer when it is <c>target</c> or <c>seller</c>, the customer or supplier of a contract. A copy of the <c>counterparty</c> fact; <c>null</c> when there is none or the name was not found in the text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("counterparty")]
    public string? Counterparty { get; init; }

    /// <summary>
    /// The facts of the event, each quoted from the document. Which names can appear depends on <c>type</c> (see <c>CorporateEventFact.name</c>). May be empty: the type is published even when no fact could be quoted.
    /// </summary>
    [JsonPropertyName("facts")]
    public required IReadOnlyList<CorporateEventFact> Facts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>true</c> when nothing was withheld: every quoted fact was found in the document and every enumerated one is a known value. <c>false</c> when at least one fact was dropped by that check, or while the facts are still being read (the row then carries the type and an empty <c>facts</c>). The facts that ARE present have all passed the check either way.
    /// </summary>
    [JsonPropertyName("verified")]
    public required bool Verified { get; init; }

    /// <summary>
    /// Other events the same document reports, each with its own type and facts — typically a dividend, a buyback or a guidance change inside an earnings release. <c>event_type=</c> matches these too. Empty when the document reports one event. Since 2026-11-16 an entry may repeat <c>type</c> for one more PART of the same event: each further note or loan tranche (<c>debt_financing</c>), offering (<c>offering</c>) or executive (<c>exec_change</c>) of the document is its own entry with its own facts, the first part being the event itself.
    /// </summary>
    [JsonPropertyName("also")]
    public required IReadOnlyList<CorporateSecondaryEvent> Also
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CorporateEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Stage.ValueEquals(other.Stage)
            && Role.ValueEquals(other.Role)
            && Counterparty.ValueEquals(other.Counterparty)
            && Facts.ValueEquals(other.Facts)
            && Verified.ValueEquals(other.Verified)
            && Also.ValueEquals(other.Also)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Stage);
        hash.AddValue(Role);
        hash.AddValue(Counterparty);
        hash.AddValue(Facts);
        hash.AddValue(Verified);
        hash.AddValue(Also);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
