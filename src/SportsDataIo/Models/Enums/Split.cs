using System;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Enum;

namespace SportsDataIo.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Split>))]
public sealed record Split : OpenStringEnum<Split>
{
    private Split(string value) : base(value)
    {
    }

    public static readonly Split L = new("L");

    public static readonly Split R = new("R");

    public static readonly Split S = new("S");

    public TResult Match<TResult>(Func<TResult> onL,
        Func<TResult> onR,
        Func<TResult> onS,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == L => onL(),
            _ when this == R => onR(),
            _ when this == S => onS(),
            _ => otherwise(Value)
        };

    public void Match(Action onL, Action onR, Action onS, Action<string> otherwise)
    {
        if (this == L) onL();
        else if (this == R) onR();
        else if (this == S) onS();
        else otherwise(Value);
    }
}
