using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alphaai.Core.Extensions;
using Alphaai.Core.Models;

namespace Alphaai.Models;

public record SymbolDirectory
{
    [JsonPropertyName("most_active")]
    public required IReadOnlyList<DirectorySymbol> MostActive
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sectors")]
    public required IReadOnlyList<DirectorySector> Sectors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SymbolDirectory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MostActive.ValueEquals(other.MostActive)
            && Sectors.ValueEquals(other.Sectors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MostActive);
        hash.AddValue(Sectors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
