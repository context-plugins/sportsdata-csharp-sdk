using System;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Enum;

namespace SportsDataIo.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Include>))]
public sealed record Include : OpenStringEnum<Include>
{
    private Include(string value) : base(value)
    {
    }

    public static readonly Include Available = new("available");

    public static readonly Include Unlisted = new("unlisted");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUnlisted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Unlisted => onUnlisted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onUnlisted, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Unlisted) onUnlisted();
        else otherwise(Value);
    }
}
