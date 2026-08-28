using System.Text.Json.Serialization;
using SportsData.Core.Enum;

namespace SportsData.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Split>))]
public sealed record Split : StringEnum<Split>
{
    private Split(string value) : base(value)
    {
    }

    public static readonly Split L = new("L");

    public static readonly Split R = new("R");

    public static readonly Split S = new("S");

    public static Split FromValue(string value) => FromValueCore(value);
}
