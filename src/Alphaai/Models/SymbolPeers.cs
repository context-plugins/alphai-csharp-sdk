using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;
using Alphaai.Models.Enums;

namespace Alphaai.Models;

public record SymbolPeers
{
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Industry (or sector) label the peers share; empty if none.
    /// </summary>
    [JsonPropertyName("group")]
    public required string Group
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("group_kind")]
    public required GroupKind GroupKind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("peers")]
    public required IReadOnlyList<SymbolPeer> Peers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SymbolPeers? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Group.ValueEquals(other.Group)
            && GroupKind.ValueEquals(other.GroupKind)
            && Peers.ValueEquals(other.Peers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Group);
        hash.AddValue(GroupKind);
        hash.AddValue(Peers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
