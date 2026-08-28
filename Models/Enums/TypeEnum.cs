using System.Text.Json.Serialization;
using SportsData.Core.Enum;

namespace SportsData.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : StringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Current = new("current");

    public static readonly TypeEnum Upcoming = new("upcoming");

    public static readonly TypeEnum Completed = new("completed");

    public static readonly TypeEnum Recent = new("recent");

    public static readonly TypeEnum All = new("all");

    public static TypeEnum FromValue(string value) => FromValueCore(value);
}
