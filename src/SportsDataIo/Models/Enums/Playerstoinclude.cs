using System;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Enum;

namespace SportsDataIo.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Playerstoinclude>))]
public sealed record Playerstoinclude : OpenStringEnum<Playerstoinclude>
{
    private Playerstoinclude(string value) : base(value)
    {
    }

    public static readonly Playerstoinclude All = new("all");

    public static readonly Playerstoinclude Fantasy = new("fantasy");

    public static readonly Playerstoinclude Idp = new("idp");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onFantasy,
        Func<TResult> onIdp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Fantasy => onFantasy(),
            _ when this == Idp => onIdp(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onFantasy, Action onIdp, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Fantasy) onFantasy();
        else if (this == Idp) onIdp();
        else otherwise(Value);
    }
}
