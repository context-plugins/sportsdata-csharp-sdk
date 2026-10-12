using System;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Enum;

namespace SportsDataIo.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Current = new("current");

    public static readonly TypeEnum Upcoming = new("upcoming");

    public static readonly TypeEnum Completed = new("completed");

    public static readonly TypeEnum Recent = new("recent");

    public static readonly TypeEnum All = new("all");

    public TResult Match<TResult>(Func<TResult> onCurrent,
        Func<TResult> onUpcoming,
        Func<TResult> onCompleted,
        Func<TResult> onRecent,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Current => onCurrent(),
            _ when this == Upcoming => onUpcoming(),
            _ when this == Completed => onCompleted(),
            _ when this == Recent => onRecent(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onCurrent,
        Action onUpcoming,
        Action onCompleted,
        Action onRecent,
        Action onAll,
        Action<string> otherwise)
    {
        if (this == Current) onCurrent();
        else if (this == Upcoming) onUpcoming();
        else if (this == Completed) onCompleted();
        else if (this == Recent) onRecent();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
